using System;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    public abstract class EnemyAbstract
    {
        public float Health { get; set; }
        public float MaxHealth { get; set; }
        public float Speed { get; set; }
        public float Damage { get; set; }
        public Vector2 Position { get; set; }
        public bool IsAlive { get; set; }

        public EnemyAbstract()
        {
            IsAlive = true;
        }

        public abstract void MoveTowardPlayer(Vector2 playerPosition, float deltaTime);

        public virtual void TakeDamage(float dmg)
        {
            Health -= dmg;
            Console.WriteLine($"{GetType().Name} took {dmg} damage. Health: {Health}/{MaxHealth}");
            if (Health <= 0)
            {
                IsAlive = false;
                OnDeath();
            }
        }

        public abstract void OnDeath();

        public virtual void Update(Vector2 playerPosition, float deltaTime)
        {
            if (IsAlive)
            {
                MoveTowardPlayer(playerPosition, deltaTime);
            }
        }
    }
}