using UnityEngine;

public class PatrolSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PatrolAgent patrolPrefab;
    [SerializeField] private PatrolArea patrolArea;

    [Header("Fixed Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Settings")]
    [SerializeField] private int agentsToSpawn = 3;
    [SerializeField] private float yLevel = 0f;

    private void Start()
    {
        SpawnAgents();
    }

    private void SpawnAgents()
    {
        if (patrolPrefab == null)
        {
            Debug.LogError("falta asignar el prefab del patrullero.");
            return;
        }

        if (patrolArea == null)
        {
            Debug.LogError("falta asignar el PatrolArea.");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("no hay puntos de spawn asignados.");
            return;
        }

        int totalToSpawn = Mathf.Min(agentsToSpawn, spawnPoints.Length);

        for (int i = 0; i < totalToSpawn; i++)
        {
            Transform spawnPoint = spawnPoints[i];

            PatrolAgent newAgent = Instantiate(
                patrolPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

            IPatrolPoint pointProvider =
                new SquarePatrolPoint(
                    patrolArea.transform,
                    patrolArea.SquareSize,
                    yLevel
                );

            newAgent.Initialize(pointProvider);
        }
    }
}