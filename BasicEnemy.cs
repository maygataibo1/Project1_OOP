using System;
using Microsoft.Xna.Framework;
using Project1_OOP;

namespace Project1_OOP
{
    public class BasicEnemy : EnemyAbstract
    {
        public BasicEnemy()
        {
            Health = 60f;
            MaxHealth = 60f;
            Speed = 80f;
            Damage = 8f;
        }

        public override void MoveTowardPlayer(Vector2 playerPosition, float deltaTime)
        {
            Vector2 direction = playerPosition - Position;
            if (direction.Length() > 0)
            {
                direction.Normalize();
                Position += direction * Speed * deltaTime;
            }
        }

        public override void OnDeath()
        {
            Console.WriteLine("BasicEnemy defeated! Dropping EXP...");
        }
    }
}