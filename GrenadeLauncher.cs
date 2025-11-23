using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    internal class GrenadeLauncher : WeaponAbstract
    {
        public float ExplosionRadius { get; set; }
        public float ExplosionDamage { get; set; }
        public bool IsSignature { get; set; }

        public GrenadeLauncher()
        {
            Damage = 40f;
            FireRate = 1.2f;
            Range = 400f;
            ExplosionRadius = 100f;
            ExplosionDamage = 50f;
            IsSignature = true;
        }

        public override void Fire(Vector2 position, Vector2 direction, List<Projectile> projectiles)
        {
            Console.WriteLine("Grenade Launcher: Launching explosive!");
            projectiles.Add(new Projectile
            {
                Position = position,
                Velocity = direction * 300f,
                Damage = Damage,
                LifeTime = Range / 300f,
                IsExplosive = true,
                ExplosionRadius = ExplosionRadius,
                ExplosionDamage = ExplosionDamage
            });
        }
    }
}
