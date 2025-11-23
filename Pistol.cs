using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    internal class Pistol : WeaponAbstract
    {
        public int AmmoCapacity { get; set; }
        public float ReloadTime { get; set; }

        public Pistol()
        {
            Damage = 10f;
            FireRate = 0.5f;
            Range = 300f;
            AmmoCapacity = 12;
            ReloadTime = 2f;
        }

        public override void Fire(Vector2 position, Vector2 direction, List<Projectile> projectiles)
        {
            Console.WriteLine("Pistol: Firing a single bullet");
            projectiles.Add(new Projectile
            {
                Position = position,
                Velocity = direction * 400f,
                Damage = Damage,
                LifeTime = Range / 400f


            });

        }
    }
}
