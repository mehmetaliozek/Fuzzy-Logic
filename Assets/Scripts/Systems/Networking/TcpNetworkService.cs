using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class TcpNetworkService : INetworkClient, IInitializable, IDisposable, ITickable
{
    private readonly SimpleTcpClient _tcpClient;
    private readonly ConcurrentQueue<string> _mainThreadQueue;
    private bool _isDisposed = false;

    public event Action<string> OnMessageReceived;

    public TcpNetworkService()
    {
        _tcpClient = new SimpleTcpClient();
        _mainThreadQueue = new ConcurrentQueue<string>();
    }

    public void Initialize()
    {
        ConnectWithRetryAsync();
    }

    private async void ConnectWithRetryAsync()
    {
        Debug.Log("[NetworkService] Python sunucusunun hazır olması bekleniyor (3 saniye)...");

        await Task.Delay(3000);

        int maxRetries = 5;
        int delayBetweenRetries = 1000;

        for (int i = 0; i < maxRetries; i++)
        {
            if (_isDisposed) return;

            try
            {
                Debug.Log($"[NetworkService] Bağlantı deneniyor... ({i + 1}/{maxRetries})");

                _tcpClient.Connect("127.0.0.1", 65432);

                _tcpClient.OnMessageReceived += HandleBackgroundData;
                Debug.Log("<color=green>[NetworkService] BAŞARILI! Sunucuya bağlanıldı.</color>");
                return;
            }
            catch (Exception)
            {
                Debug.LogWarning("[NetworkService] Bağlantı başarısız, tekrar deneniyor...");
            }

            await Task.Delay(delayBetweenRetries);
        }

        Debug.LogError("[NetworkService] Sunucuya bağlanılamadı! Python exe çalışıyor mu?");
    }

    public void Dispose()
    {
        _isDisposed = true;
        _tcpClient.Disconnect();
        _tcpClient.OnMessageReceived -= HandleBackgroundData;
        Debug.Log("[NetworkService] Bağlantı Kesildi.");
    }

    private void HandleBackgroundData(string data)
    {
        _mainThreadQueue.Enqueue(data);
    }

    public void Tick()
    {
        while (_mainThreadQueue.TryDequeue(out string message))
        {
            OnMessageReceived?.Invoke(message);
        }
    }

    public void SendMessage(string message)
    {
        _tcpClient.Send(message);
    }
}