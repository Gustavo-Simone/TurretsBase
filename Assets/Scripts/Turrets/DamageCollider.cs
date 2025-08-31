using HealthBase;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Turret
{
    [RequireComponent(typeof(Collider))]
    public class DamageCollider : MonoBehaviour
    {
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private float damage;

        [Header("End")]
        [SerializeField] private bool hasEnd;
        [SerializeField] private float endDelay;
        [SerializeField] private bool destroyOnEnd;
        [SerializeField] private UnityEvent onEnd;

        private Collider col;

        private void Start()
        {
            col = GetComponent<Collider>();
            if (hasEnd)
            {
                StartCoroutine(EndAfterDelay());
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

        public void SetDamage(float damage)
        {
            this.damage = damage;
        }

        private IEnumerator EndAfterDelay()
        {
            yield return new WaitForSeconds(0.1f);
            col.enabled = false;
            yield return new WaitForSeconds(endDelay);

            onEnd?.Invoke();

            if (destroyOnEnd)
                Destroy(gameObject);
        }
    }
}
