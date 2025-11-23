using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    internal class Shotgun : WeaponAbstract
    {
        public int PelletCount { get; set; }
        public float SpreadAngle { get; set; }

        public Shotgun()
        {
            Damage = 25f;
            FireRate = 0.8f;
            Range = 200f;
            PelletCount = 5;
            SpreadAngle = 30f;
        }

        public override void Fire(Vector2 position, Vector2 direction, List<Projectile> projectiles)
        {
            Console.WriteLine($"Shotgun: Firing {PelletCount} pellets");
            float angleStep = SpreadAngle / (PelletCount - 1);
            float startAngle = -SpreadAngle / 2f;

            for(int i =0; i < PelletCount; i++)
            {
                float angle = startAngle + (angleStep * i);
                Vector2 spreadDirection = RotateVector(direction, angle);

                projectiles.Add(new Projectile
                {
                    Position = position,
                    Velocity = spreadDirection * 350f,
                    Damage = Damage / PelletCount,
                    LifeTime = Range / 350f
                });
            }
        }

        private Vector2 RotateVector(Vector2 v, float degrees)
        {
            float radians = MathHelper.ToRadians(degrees);
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);
            return new Vector2(v.X * cos - v.Y * sin, v.X * sin + v.Y * cos);
        }
    }
}
