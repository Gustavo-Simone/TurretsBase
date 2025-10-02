using HealthBase;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Turret
{
    public class TickDamageCollider : DamageCollider
    {
        [Header("Tick Settings")]
        [SerializeField] private bool autoStart = false;
        [SerializeField] private int tickQnt = 3;
        [SerializeField] private float tickInterval = 0.2f;
        [SerializeField] private bool destroyOnEndTick = true;
        [SerializeField] private UnityEvent OnEndTick;

        private Coroutine tickRoutine;

        private void Awake()
        {
            base.Awake();

            if (autoStart)
                StartTickDamage();
        }

        public void StartTickDamage()
        {
            if (tickRoutine != null)
                StopCoroutine(tickRoutine);

            tickRoutine = StartCoroutine(TickRoutine());
        }

        public void StopTickDamage()
        {
            if (tickRoutine != null) StopCoroutine(tickRoutine);
            col.enabled = false;
        }

        public void SetTickDamage(int qnt, float interval)
        {
            tickQnt = qnt;
            tickInterval = interval;
        }

        private IEnumerator TickRoutine()
        {
            for (int i = 0; i < tickQnt; i++)
            {
                col.enabled = true;

                yield return new WaitForSeconds(tickInterval);
            }

            OnEndTick?.Invoke();

            if (destroyOnEndTick)
                Destroy(transform.gameObject);
        }
    }
}
