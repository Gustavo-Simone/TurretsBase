using HealthBase;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Turret
{
    [RequireComponent(typeof(Collider))]
    public class DamageCollider : MonoBehaviour
    {
        [Header("Destroy")]
        [SerializeField] private bool destroyAfterSeconds = false;
        [SerializeField] private float secondsToDestroy = 1f;
        protected LayerMask targetLayer;
        protected float damage;
        protected Collider col;

        protected void Awake()
        {
            col = GetComponent<Collider>();
            if (destroyAfterSeconds)
            {
                Destroy(gameObject, secondsToDestroy);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            // Check if the other object is in the target layer
            if ((targetLayer.value & (1 << other.gameObject.layer)) == 0)
                return;

            // Try to get a Health component (or whatever script handles damage)
            if (other.TryGetComponent(out Health health))
            {
                health.TakeDamage(damage);
            }
        }

        public void SetDamage(float damage, LayerMask targetLayer)
        {
            this.damage = damage;
            this.targetLayer = targetLayer;
        }
    }
}
