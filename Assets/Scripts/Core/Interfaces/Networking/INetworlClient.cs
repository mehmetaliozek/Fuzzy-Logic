using System;

public interface INetworkClient
{
    void SendMessage(string message);

    event Action<string> OnMessageReceived;
}