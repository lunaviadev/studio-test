using System.Collections;
using Prototype.Core;
using UnityEngine;
using UnityEngine.AI;

namespace Prototype.Enemies
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private EnemyController enemyPrefab;
        [Tooltip("Spawned in order, looping. Add several definitions to mix variants.")]
        [SerializeField] private EnemyDefinition[] definitions;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private Health player;
        [SerializeField, Range(1, 20)] private int maxAlive = 3;
        [SerializeField, Range(0f, 10f)] private float respawnDelay = 2f;
        [Tooltip("Spawn points closer than this to the player are skipped, to avoid unfair spawns.")]
        [SerializeField, Range(0f, 20f)] private float minDistanceFromPlayer = 6f;

        private int alive;
        private int nextDefinition;
        private int nextPoint;

        private void Start()
        {
            for (int i = 0; i < maxAlive; i++)
                Spawn();
        }

        private void Spawn()
        {
            if (enemyPrefab == null || definitions.Length == 0 || spawnPoints.Length == 0)
            {
                Debug.LogWarning("EnemySpawner is missing a prefab, definition or spawn point.", this);
                return;
            }
            if (player == null || player.IsDead)
                return;

            Vector3 position = PickSpawnPosition();
            EnemyController enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
            enemy.Initialise(definitions[nextDefinition], player);
            nextDefinition = (nextDefinition + 1) % definitions.Length;

            alive++;
            enemy.GetComponent<Health>().Died += OnEnemyDied;
        }

        private Vector3 PickSpawnPosition()
        {
            Vector3 chosen = spawnPoints[nextPoint].position;
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                Transform candidate = spawnPoints[(nextPoint + i) % spawnPoints.Length];
                if (Vector3.Distance(candidate.position, player.transform.position) >= minDistanceFromPlayer)
                {
                    chosen = candidate.position;
                    nextPoint = (nextPoint + i + 1) % spawnPoints.Length;
                    break;
                }
            }

            return NavMesh.SamplePosition(chosen, out NavMeshHit hit, 3f, NavMesh.AllAreas) ? hit.position : chosen;
        }

        private void OnEnemyDied()
        {
            alive--;
            StartCoroutine(RespawnAfterDelay());
        }

        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSeconds(respawnDelay);
            if (alive < maxAlive)
                Spawn();
        }
    }
}
