using UnityEngine;
using System.Collections.Generic;
using Zenject;
using System.Linq;

public class LootSpawner : MonoBehaviour
{
    [field: SerializeField]
    private GameManager GameManager { get; set; }

    [Inject]
    private DiContainer _container;

    [Header("Loot Prefabları")]
    [SerializeField] private GameObject ammoBoxPrefab;
    [SerializeField] private GameObject survivalKitPrefab;
    [SerializeField] private GameObject medkitPrefab;

    [Header("Referanslar")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform lootSpawnPointsParent;
    private List<Transform> lootSpawnPoints;

    private float _timer;

    private void Awake()
    {
        lootSpawnPoints = lootSpawnPointsParent.GetComponentsInChildren<Transform>().ToList();
    }

    private void Update()
    {
        if (GameManager.Response.action == null) return;

        bool spawnSignal = GameManager.Response.action.spawn_loot;
        string currentRequestedLoot = GameManager.Response.action.loot_item;

        _timer += Time.deltaTime;

        if (_timer >= 20 && spawnSignal)
        {
            if (currentRequestedLoot != "NONE")
            {
                SpawnLoot(currentRequestedLoot);
            }
            _timer = 0f;
        }
    }

    private void SpawnLoot(string lootType)
    {
        GameObject prefabToSpawn = null;

        switch (lootType)
        {
            case "AMMO_BOX":
                prefabToSpawn = ammoBoxPrefab;
                break;
            case "SURVIVAL_KIT":
                prefabToSpawn = survivalKitPrefab;
                break;
            case "MEDKIT":
                prefabToSpawn = medkitPrefab;
                break;
            case "NONE":
            default:
                return;
        }

        if (prefabToSpawn == null || lootSpawnPoints.Count == 0) return;

        var selectedPoint = lootSpawnPoints
            .OrderBy(point => Vector3.Distance(point.position, player.position))
            .Take(1)
            .FirstOrDefault();

        _container.InstantiatePrefab(prefabToSpawn, selectedPoint.position, Quaternion.identity, null);
    }
}