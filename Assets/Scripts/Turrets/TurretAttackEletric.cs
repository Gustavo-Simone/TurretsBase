using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Turret
{
    public class TurretAttackEletric : TurretAttack
    {
        [SerializeField] private GameObject electricProjectile;
        [SerializeField] private float lineChainRange = 10f;
        [SerializeField] private int lineJumps = 3;
        [SerializeField] private Transform _firePoint;


        protected override void Attack()
        {
            if (sensor.CurrentTarget == null) return;

            ElectricLine electricProjectile = Instantiate(this.electricProjectile, _firePoint.position, Quaternion.identity).GetComponent<ElectricLine>();
            electricProjectile.InitializeLine(_firePoint, sensor.CurrentTarget.transform, lineChainRange, lineJumps, damage);
        }
    }
}
