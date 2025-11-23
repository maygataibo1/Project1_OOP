using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    public class Rifle: WeaponAbstract
    {
        public float Accuracy {  get; set; }
        public int BurstCount { get; set; }

        public Rifle()
        {
            Damage = 20f;
            FireRate = 1.0f;
            Range = 400f;
            Accuracy = 0.9f;
            BurstCount = 3;
        }

        public override void Fire(Vector2 position, Vector2 direction, List<Projectile> projectiles)
        {
            Console.WriteLine($"Rifle: Firing {BurstCount} -- round burst");
            Random rand = new Random();

            for(int i = 0; i < BurstCount; i++)
            {
                Vector2 spread = direction;
                if (Accuracy < 1.0f)
                {
                    float deviation = (1f - Accuracy) * 20f;
                    float angle = (float)(rand.NextDouble() * deviation - deviation / 2);
                    spread = RotateVector(direction, angle);
                }

                projectiles.Add(new Projectile
                {
                    Position = position,
                    Velocity = spread * 500f,
                    Damage = Damage,
                    LifeTime = Range / 500f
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
