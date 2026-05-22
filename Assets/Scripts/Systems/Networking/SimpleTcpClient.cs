using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class SimpleTcpClient
{
    private TcpClient socket;
    private NetworkStream stream;
    private Thread receiveThread;
    private bool isRunning;

    public event Action<string> OnMessageReceived;

    public void Connect(string ip, int port)
    {
        try
        {
            socket = new TcpClient(ip, port);
            stream = socket.GetStream();
            isRunning = true;

            receiveThread = new Thread(ListenForData);
            receiveThread.IsBackground = true;
            receiveThread.Start();
        }
        catch (Exception e)
        {
            Console.WriteLine("Bağlantı Hatası: " + e.Message);
        }
    }

    public void Send(string message)
    {
        if (socket == null || !socket.Connected) return;

        try
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            stream.Write(data, 0, data.Length);
        }
        catch (Exception e)
        {
            Console.WriteLine("Gönderme Hatası: " + e.Message);
        }
    }

    private void ListenForData()
    {
        byte[] buffer = new byte[1024];
        while (isRunning)
        {
            try
            {
                if (!stream.DataAvailable)
                {
                    Thread.Sleep(10);
                    continue;
                }

                int length = stream.Read(buffer, 0, buffer.Length);
                if (length == 0) break;

                string incomingData = Encoding.UTF8.GetString(buffer, 0, length);

                OnMessageReceived?.Invoke(incomingData);
            }
            catch
            {
                isRunning = false;
                break;
            }
        }
    }

    public void Disconnect()
    {
        isRunning = false;
        receiveThread?.Abort();
        socket?.Close();
    }
}
