using UnityEngine;

namespace Spawner
{
    public class SpawnObject : MonoBehaviour
    {
        private SpawnerManager spawnerManager;

        public void Initialize(SpawnerManager manager)
        {
            spawnerManager = manager;
        }
    }
}
