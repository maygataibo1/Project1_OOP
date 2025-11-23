using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    public abstract class WeaponAbstract
    {
        public float Damage {  get; set; }
        public float FireRate { get; set; }
        public float Range { get; set; }

        protected float timeSinceLastFire = 0f;

        public abstract void Fire(Vector2 position, Vector2 direction, List<Projectile> projectiles);

        public bool CanFire(float deltaTime)
        {
            timeSinceLastFire += deltaTime;
            if(timeSinceLastFire >= FireRate)
            {
                timeSinceLastFire = 0f;
                return true;

            }
            return false;
        }
    }
}
