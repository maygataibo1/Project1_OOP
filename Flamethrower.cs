using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    internal class Flamethrower: WeaponAbstract
    {
        public float BurnDamage { get; set; }
        public float BurnDuration { get; set; }
        public bool IsSignature {  get; set; }

        public Flamethrower()
        {
            Damage = 35f;
            FireRate = 0.6f;
            BurnDamage = 10f;
            BurnDuration = 3f;
            IsSignature = true;
        }

        public override void Fire(Vector2 position, Vector2 direction, List<Projectile> projectiles)
        {
            Console.WriteLine("Flamethrower shooting flames!");
            Random rand = new Random();

            for(int i =0; i < 8; i++)
            {
                float angle = (float)(rand.NextDouble() * 40 - 20);
                Vector2 spread = RotateVector(direction, angle);

                projectiles.Add(new Projectile
                {
                    Position = position,
                    Velocity = spread * 250f,
                    Damage = Damage,
                    LifeTime = Range / 250f,
                    IsBurning = true,
                    BurnDamage = BurnDamage,
                    BurnDuration = BurnDuration,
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
