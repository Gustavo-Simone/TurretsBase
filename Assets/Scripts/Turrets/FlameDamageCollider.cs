using HealthBase;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Turret
{
    public class FlameDamageCollider : MonoBehaviour
    {
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private float damage;
        [SerializeField] private float tickTime = 0.5f; // Time between damage ticks
        [SerializeField] private int tickQnt = 5; // Number of damage ticks to apply
        [SerializeField] private bool autoStart = true;
        [SerializeField] private UnityEvent OnEnd;
        
        private Collider damageCollider;
        private Coroutine damageCoroutine;

        private void Awake()
        {
            damageCollider = GetComponent<Collider>();
            damageCollider.enabled = false; // Start disabled

            if (autoStart)
            {
                ActivateDamage();
            }
        }

        public void ActivateDamage()
        {
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
            }

            damageCoroutine = StartCoroutine(DamageSequence());
        }

        private IEnumerator DamageSequence()
        {
            for (int i = 0; i < tickQnt; i++)
            {
                damageCollider.enabled = true;

                yield return null; // wait one frame

                damageCollider.enabled = false;

                if (i < tickQnt - 1)
                {
                    yield return new WaitForSeconds(tickTime);
                }
            }

            damageCoroutine = null;

            OnEnd.Invoke();
        }

        private void OnTriggerEnter(Collider other)
        {
            // Check if the other object is in the target layer
            if ((targetLayer.value & (1 << other.gameObject.layer)) == 0)
                return;

            // Try to get a Health component
            if (other.TryGetComponent(out Health health))
            {
                health.TakeDamage(damage);
            }
        }

        public void SetDamage(float damage, float tickTime, int tickQnt)
        {
            this.damage = damage;
            this.tickQnt = tickQnt;
            this.tickTime = tickTime;

            ActivateDamage();
        }

        private void OnDisable()
        {
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
                damageCoroutine = null;
            }
            damageCollider.enabled = false;
        }
    }
}
