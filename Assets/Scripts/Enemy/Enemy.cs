using UnityEngine;
using UnityEngine.AI;
using HealthBase;

namespace EnemyAI
{
    public class EnemyOrbiterAI : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent agent;
        private Transform destination;
        private Health Health;

        void Start()
        {
            Health = GetComponent<Health>();
            destination = GameObject.FindGameObjectWithTag("Player").transform;
        }

        void Update()
        {
            agent.SetDestination(destination.transform.position);
        }

        private void OnDrawGizmos()
        {
            if (agent != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(agent.destination, 0.5f);
            }
        }
    }

}
