using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spawner
{
    public class SpawnerManager : MonoBehaviour
    {
        [SerializeField] private List<Wave> waves = new List<Wave>();
        [SerializeField] private SpawnStartType spawnStartType = SpawnStartType.Point;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float lineLength = 10f;
        [SerializeField] private float circleRadius = 5f;

        [Header("Gizmos Settings")]
        [SerializeField] private Color gizmoColor = Color.red;
        [SerializeField] private bool alwaysDrawGizmos = true;
        [SerializeField] private float gizmoSphereSize = 0.5f;

        private int currentWaveIndex = 0;
        private bool isSpawning = false;
        private int enemiesRemainingInWave = 0;

        public enum SpawnStartType
        {
            Point,
            Line,
            Circle
        }

        private void Start()
        {
            if (waves.Count > 0)
            {
                StartNextWave();
            }
            else
            {
                Debug.LogWarning("No waves configured in SpawnerManager");
            }
        }

        public void StartNextWave()
        {
            if (currentWaveIndex < waves.Count && !isSpawning)
            {
                StartCoroutine(SpawnWave(waves[currentWaveIndex]));
                currentWaveIndex++;
            }
        }

        private IEnumerator SpawnWave(Wave wave)
        {
            isSpawning = true;
            enemiesRemainingInWave = wave.NumberOfEnemies;

            for (int i = 0; i < wave.NumberOfEnemies; i++)
            {
                SpawnEnemy(wave.EnemyPrefab);
                yield return new WaitForSeconds(wave.TimeBetweenEnemies);
            }

            isSpawning = false;
        }

        private void SpawnEnemy(GameObject enemyPrefab)
        {
            if (enemyPrefab == null)
            {
                Debug.LogError("Enemy prefab is null!");
                return;
            }

            Vector3 spawnPosition = GetSpawnPosition();
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        }

        private Vector3 GetSpawnPosition()
        {
            switch (spawnStartType)
            {
                case SpawnStartType.Point:
                    return spawnPoint != null ? spawnPoint.position : transform.position;

                case SpawnStartType.Line:
                    float randomX = Random.Range(-lineLength / 2f, lineLength / 2f);
                    Vector3 linePos = spawnPoint != null ? spawnPoint.position : transform.position;
                    return new Vector3(linePos.x + randomX, linePos.y, linePos.z);

                case SpawnStartType.Circle:
                    float angle = Random.Range(0f, 360f);
                    Vector3 circleCenter = spawnPoint != null ? spawnPoint.position : transform.position;
                    float x = circleCenter.x + circleRadius * Mathf.Cos(angle * Mathf.Deg2Rad);
                    float z = circleCenter.z + circleRadius * Mathf.Sin(angle * Mathf.Deg2Rad);
                    return new Vector3(x, circleCenter.y, z);

                default:
                    return transform.position;
            }
        }

        // Call this method when an enemy is destroyed
        public void OnEnemyDestroyed()
        {
            enemiesRemainingInWave--;

            // Check if wave is complete and start next wave if auto-progression is desired
            if (enemiesRemainingInWave <= 0 && !isSpawning && currentWaveIndex < waves.Count)
            {
                StartNextWave();
            }
        }

        public bool AreAllWavesComplete()
        {
            return currentWaveIndex >= waves.Count && enemiesRemainingInWave <= 0;
        }

        public int GetCurrentWaveNumber()
        {
            return currentWaveIndex;
        }

        public int GetTotalWaves()
        {
            return waves.Count;
        }

        public int GetEnemiesRemainingInWave()
        {
            return enemiesRemainingInWave;
        }

        #region Draw Gizmos

        private void OnDrawGizmos()
        {
            DrawSpawnGizmos();
        }

        private void DrawSpawnGizmos()
        {
            Gizmos.color = gizmoColor;
            Vector3 center = spawnPoint != null ? spawnPoint.position : transform.position;

            switch (spawnStartType)
            {
                case SpawnStartType.Point:
                    DrawPointGizmo(center);
                    break;

                case SpawnStartType.Line:
                    DrawLineGizmo(center);
                    break;

                case SpawnStartType.Circle:
                    DrawCircleGizmo(center);
                    break;
            }
        }

        private void DrawPointGizmo(Vector3 center)
        {
            // Draw a sphere at the spawn point
            Gizmos.DrawSphere(center, gizmoSphereSize);

            // Draw crosshairs for better visibility
            float crossSize = gizmoSphereSize * 2f;
            Gizmos.DrawLine(center - Vector3.right * crossSize, center + Vector3.right * crossSize);
            Gizmos.DrawLine(center - Vector3.forward * crossSize, center + Vector3.forward * crossSize);
            Gizmos.DrawLine(center - Vector3.up * crossSize, center + Vector3.up * crossSize);
        }

        private void DrawLineGizmo(Vector3 center)
        {
            // Draw the line endpoints
            Vector3 startPoint = center - Vector3.right * (lineLength / 2f);
            Vector3 endPoint = center + Vector3.right * (lineLength / 2f);

            // Draw the main line
            Gizmos.DrawLine(startPoint, endPoint);

            // Draw endpoints as spheres
            Gizmos.DrawSphere(startPoint, gizmoSphereSize);
            Gizmos.DrawSphere(endPoint, gizmoSphereSize);

            // Draw perpendicular markers along the line
            int markers = Mathf.FloorToInt(lineLength / 2f);
            for (int i = 1; i < markers; i++)
            {
                float t = i / (float)markers;
                Vector3 markerPos = Vector3.Lerp(startPoint, endPoint, t);

                // Draw small perpendicular lines as markers
                float markerSize = gizmoSphereSize * 0.5f;
                Gizmos.DrawLine(markerPos - Vector3.forward * markerSize, markerPos + Vector3.forward * markerSize);
                Gizmos.DrawLine(markerPos - Vector3.up * markerSize, markerPos + Vector3.up * markerSize);
            }
        }

        private void DrawCircleGizmo(Vector3 center)
        {
            // Draw the circle outline
            DrawWireCircle(center, circleRadius, 32);

            // Draw center point
            Gizmos.DrawSphere(center, gizmoSphereSize);

            // Draw radius line
            Gizmos.DrawLine(center, center + Vector3.forward * circleRadius);

            // Draw cross at center
            float crossSize = gizmoSphereSize * 1.5f;
            Gizmos.DrawLine(center - Vector3.right * crossSize, center + Vector3.right * crossSize);
            Gizmos.DrawLine(center - Vector3.forward * crossSize, center + Vector3.forward * crossSize);
        }

        private void DrawWireCircle(Vector3 center, float radius, int segments)
        {
            float angle = 0f;
            float angleIncrement = 360f / segments;

            Vector3 previousPoint = center + new Vector3(Mathf.Cos(0) * radius, 0, Mathf.Sin(0) * radius);

            for (int i = 0; i <= segments; i++)
            {
                angle = i * angleIncrement * Mathf.Deg2Rad;
                Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
                Gizmos.DrawLine(previousPoint, nextPoint);
                previousPoint = nextPoint;
            }
        }
        #endregion
    }
}
