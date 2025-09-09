using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TcpSocket
{
    public class TcpSocket : IDisposable
    {
        private readonly Socket _socket;
        private readonly byte[] _recvBuffer;
        private bool _disposed;

        public event Action<string>? OnMessageReceived;
        public event Action? OnDisconnected;

        public TcpSocket(int bufferSize = 1024)
        {
            _socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
            _recvBuffer = new byte[bufferSize];
        }

        public async Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
        {
            await _socket.ConnectAsync(host, port, cancellationToken);
            StartReceiveLoop();
        }

        public async Task SendAsync(string message, CancellationToken cancellationToken = default)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TcpSocket));
            byte[] data = Encoding.UTF8.GetBytes(message);
            await _socket.SendAsync(data, SocketFlags.None, cancellationToken);
        }

        private void StartReceiveLoop()
        {
            Task.Run(async () =>
            {
                try
                {
                    while (!_disposed)
                    {
                        int bytesRead = await _socket.ReceiveAsync(_recvBuffer, SocketFlags.None);
                        if (bytesRead == 0)
                        {
                            // Socket closed gracefully
                            OnDisconnected?.Invoke();
                            Dispose();
                            break;
                        }

                        string message = Encoding.UTF8.GetString(_recvBuffer, 0, bytesRead);
                        Task.Run(() => OnMessageReceived?.Invoke(message));
                    }
                }
                catch (SocketException)
                {
                    OnDisconnected?.Invoke();
                }
                catch (ObjectDisposedException)
                {
                    // Socket disposed
                }
            });
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            try { _socket.Shutdown(SocketShutdown.Both); } catch { }
            _socket.Close();
        }
    }
}
