using System.Collections.Generic;
using UnityEngine;

namespace Turret
{
    public class TurretAttackLaser : TurretAttack
    {
        [SerializeField] private GameObject LaserPrefab;
        [SerializeField] private int laserQnt = 1;
        [SerializeField] private float coneAngle = 25;
        [SerializeField] private Transform shotPoint;
        [SerializeField] private bool pointAtTarget = false;
        [SerializeField] private int tickQnt = 3;
        [SerializeField] private float tickInterval = 0.2f;

        protected override void Attack()
        {
            ShotLaser(laserQnt, damage);
        }

        public void ShotLaser(int qnt, float dmg)
        {
            if (sensor.CurrentTarget == null || LaserPrefab == null) return;

            Vector3 forward = sensor.LookToSensor.Target.forward;
            
            if (pointAtTarget) forward = ( new Vector3( sensor.CurrentTarget.transform.position.x, shotPoint.position.y, sensor.CurrentTarget.transform.position.z) + - shotPoint.position).normalized;
            
            Quaternion baseRot = Quaternion.LookRotation(forward, Vector3.up);

            if (qnt == 1)
            {
                SpawnLaser(baseRot, forward, dmg);
                return;
            }

            for (int i = 0; i < qnt; i++)
            {
                float angleStep = coneAngle / (qnt - 1);
                float angle = -coneAngle * 0.5f + angleStep * i;

                Quaternion rot = baseRot * Quaternion.Euler(0, angle, 0);
                Vector3 dir = rot * Vector3.forward;

                SpawnLaser(rot, dir, dmg);
            }
        }

        private void SpawnLaser(Quaternion rot, Vector3 dir, float dmg)
        {
            GameObject laser = Instantiate(LaserPrefab, shotPoint.position, rot, shotPoint);

            var damageCollider = laser.GetComponent<TickDamageCollider>();
            damageCollider.SetDamage(dmg, sensor.TargetLayer);
            damageCollider.SetTickDamage(tickQnt, tickInterval);
            damageCollider.StartTickDamage();
        }
    }
}
