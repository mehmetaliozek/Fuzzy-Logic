using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class ZombieSpawner : MonoBehaviour
{
    [Inject]
    private DiContainer Container { get; set; }

    [field: SerializeField]
    private GameManager GameManager { get; set; }

    [Header("Ayarlar")]
    [SerializeField] private GameObject basicZombie;
    [SerializeField] private GameObject strongZombie;

    [Header("Referanslar")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform spawnPointsParent;
    private List<Transform> spawnPoints = new List<Transform>();

    private float _timer;

    private void Awake()
    {
        spawnPoints = spawnPointsParent.GetComponentsInChildren<Transform>().ToList();
        spawnPoints.RemoveAt(0);
    }

    private void Update()
    {
        if (GameManager.Response.action == null) return;

        _timer += Time.deltaTime;

        if (_timer >= GameManager.Response.action.next_wave_delay)
        {
            SpawnWave();
            _timer = 0f;
        }
    }

    private void SpawnWave()
    {
        float tier = GameManager.Response.metrics.difficulty_tier;
        int zombieCount = Mathf.CeilToInt(tier * 5);

        if (spawnPoints == null || spawnPoints.Count == 0) return;

        var closestPoints = spawnPoints
            .OrderBy(point => Vector3.Distance(point.position, player.position))
            .Take(2)
            .ToList();

        for (int i = 0; i < zombieCount; i++)
        {
            Transform selectedPoint = closestPoints[Random.Range(0, closestPoints.Count)];

            Vector3 spawnOffset = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));
            Vector3 finalPosition = selectedPoint.position + spawnOffset;

            GameObject prefabToSpawn = (GameManager.Response.action.spawn_enemy == "ZOMBIE") ? basicZombie : strongZombie;

            Container.InstantiatePrefab(prefabToSpawn, finalPosition, Quaternion.identity, transform);
        }
    }
}