using UnityEngine;

namespace Spawner
{
    [System.Serializable]
    public class Wave
    {
        public float TimeBetweenEnemies;
        public int NumberOfEnemies;
        public GameObject EnemyPrefab;
    }
}
