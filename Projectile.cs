using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    public class Projectile
    {
        public Vector2 Position { get; set; } 
        public Vector2 Velocity { get; set; }

        public float Damage { get; set; }

        public float LifeTime {get; set; }
        public float Age { get; set; }
        public bool IsAlive { get; set; }

        public bool IsBurning { get; set; }
        public float BurnDamage { get; set; }
        public float BurnDuration { get; set; }

        public bool IsExplosive { get; set; }
        public float ExplosionRadius { get; set; }
        public float ExplosionDamage { get; set; }

        public Projectile()
        {
            Age = 0f;
            IsAlive = true;
            IsBurning = false;
            IsExplosive = false;
        }

        public void Update(float deltaTime)
        {
            Age += deltaTime;
            Position += Velocity * deltaTime;

            if (Age >= LifeTime)
                IsAlive = false;
        }

    }
}
