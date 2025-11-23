using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    internal class Minigun : WeaponAbstract
    {
        public float SpinUpTime { get; set; }
        public float MaxFireRate { get; set; }
        public bool IsSignature { get; set; }

        public Minigun()
        {
            Damage = 15f;
            FireRate = 0.15f;
            Range = 350f;
            SpinUpTime = 1f;
            MaxFireRate = 0.1f;
            IsSignature = true;
        }

        public override void Fire(Vector2 position, Vector2 direction, List<Projectile> projectiles)
        {
            Console.WriteLine("Minigun: Firing Rapidly!");
            projectiles.Add(new Projectile
            {
                Position = position,
                Velocity = direction * 600f,
                Damage = Damage,
                LifeTime = Range / 600f
            });
        }
    }
}
