using System.Collections;
using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    [Inject]
    private INetworkClient NetworkClient { get; set; }

    public Response Response { get; private set; }

    public float Health { get; set; } = 1;
    public float Ammo { get; set; } = 1;

    public float Accuracy { get; set; } = 1;

    public float Turn { get; set; } = 0;

    void Start()
    {
        NetworkClient.OnMessageReceived += HandleServerResponse;
        StartCoroutine(SendDataRoutine());
    }

    private IEnumerator SendDataRoutine()
    {
        while (true)
        {
            CollectAndSendData();

            yield return new WaitForSeconds(1.0f);
        }
    }

    void OnDestroy()
    {
        NetworkClient.OnMessageReceived -= HandleServerResponse;
    }

    private void CollectAndSendData()
    {
        FuzzyInputData data = new FuzzyInputData(
            health: Health,
            ammo: Ammo,
            accuracy: Accuracy,
            turn: Turn
        );

        string jsonData = JsonUtility.ToJson(data);
        NetworkClient.SendMessage(jsonData);
    }

    private void HandleServerResponse(string response)
    {
        Response = JsonUtility.FromJson<Response>(response);
    }
}
