using HealthBase;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Turret
{
    public class ElectricLine : MonoBehaviour
    {
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private float timeToReachEnd;
        [SerializeField] private LayerMask enemyLayerMask;
        [SerializeField] private Vector3 endOffset;
        [SerializeField] private Vector3 startOffset;


        private HashSet<Transform> alreadyHit = new HashSet<Transform>();
        private int remainingJumps;
        private int totalJumps;
        private float rangeToFindOtherTarget;
        private float damage;

        private bool IsFirstJump => remainingJumps == totalJumps;

        public void InitializeLine(Transform start, Transform end, float rangeToFindOtherTarget, int lineJumps, float damage)
        {
            this.rangeToFindOtherTarget = rangeToFindOtherTarget;
            this.remainingJumps = lineJumps;
            this.totalJumps = lineJumps;
            this.damage = damage;

            alreadyHit.Clear();
            alreadyHit.Add(start);
            alreadyHit.Add(end);

            StartCoroutine(GenerateLine(start, end, () =>
            {
                TryDealDamage(end);
                TryChain(end);
            }));
        }

        private void TryDealDamage(Transform target)
        {
            Health Health = target.GetComponent<Health>();
            if (Health)
                Health.TakeDamage(damage);
        }

        private IEnumerator GenerateLine(Transform begin, Transform end, UnityAction onReachEnd)
        {
            lineRenderer.transform.parent = null;
            lineRenderer.transform.position = Vector3.zero;
            lineRenderer.positionCount = 2;

            float elapsedTime = 0f;

            while (elapsedTime < timeToReachEnd)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / timeToReachEnd);

                // Recalculate current positions every frame
                Vector3 currentStartPos = IsFirstJump ? begin.position : begin.position + startOffset;
                Vector3 currentEndPos = end.position + endOffset;

                // Interpolate end position (lightning growth effect)
                Vector3 interpolatedEndPos = Vector3.Lerp(currentStartPos, currentEndPos, t);

                // Set both points
                lineRenderer.SetPosition(0, currentStartPos);
                lineRenderer.SetPosition(1, interpolatedEndPos);

                yield return null;
            }

            // Final adjustment to ensure it ends cleanly
            lineRenderer.SetPosition(0, IsFirstJump ? begin.position : begin.position + startOffset);
            lineRenderer.SetPosition(1, end.position + endOffset);

            onReachEnd?.Invoke();
        }



        private void TryChain(Transform from)
        {
            if (remainingJumps <= 0)
            {
                Destroy(gameObject); // Destroy when no jumps are left
                Destroy(lineRenderer);
                return;
            }

            Transform nextTarget = FindNextTarget(from);

            if (nextTarget != null)
            {
                alreadyHit.Add(nextTarget);
                remainingJumps--;

                StartCoroutine(GenerateLine(from, nextTarget, () =>
                {
                    TryDealDamage(nextTarget);
                    TryChain(nextTarget);
                }));
            }
            else
            {
                Destroy(gameObject); // No valid targets found — also end here
                Destroy(lineRenderer);
            }
        }


        private Transform FindNextTarget(Transform from)
        {
            Collider[] colliders = Physics.OverlapSphere(from.position, rangeToFindOtherTarget, enemyLayerMask);
            float closestDistance = float.MaxValue;
            Transform closest = null;

            foreach (var col in colliders)
            {
                Transform potential = col.transform;

                // Avoid already hit targets
                if (alreadyHit.Contains(potential))
                    continue;

                Health health = potential.GetComponent<Health>();

                float dist = Vector3.Distance(from.position, potential.position);
                if (dist < closestDistance)
                {
                    closestDistance = dist;
                    closest = potential;
                }
            }

            return closest;
        }
    }
}
