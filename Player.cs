using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    public class Player
    {
        public float Health { get; set; }
        public float MaxHealth { get; set; }
        public float Damage { get; set; }
        public float Speed { get; set; }
        public int Experience { get; set; }
        public int Level { get; set; }
        public Vector2 Position { get; set; }

        public WeaponAbstract Weapon { get; set; }
        public WeaponAbstract SignatureWeapon { get; set; }
        //public List<AbilityAbstract> Abilities { get; set; }

        private int expToNextLevel;

        public Player()
        {
            Health = 100f;
            MaxHealth = 100f;
            Damage = 15f;
            Speed = 100f;
            Experience = 0;
            Level = 1;
            expToNextLevel = 100;
            //Abilities = new List<AbilityAbstract>();
        }

        public void Attack()
        {
            if (Weapon != null)
            {
                Console.WriteLine($"Player attacks with {Weapon.GetType().Name} for {Damage + Weapon.Damage} total damage!");
            }
        }

        public void GainEXP(int amount)
        {
            Experience += amount;
            Console.WriteLine($"Gained {amount} EXP. Total: {Experience}/{expToNextLevel}");

            while (Experience >= expToNextLevel)
            {
                LevelUp();
            }
        }

        private void LevelUp()
        {
            Level++;
            Experience -= expToNextLevel;
            expToNextLevel = (int)(expToNextLevel * 1.5f); // Non-linear progression

            // Stat increases
            MaxHealth += 10f;
            Health = MaxHealth;
            Damage += 5f;
            Speed += 0.5f;

            Console.WriteLine($"LEVEL UP! Now level {Level}");
            Console.WriteLine($"Stats - HP: {MaxHealth}, DMG: {Damage}, SPD: {Speed}");
        }

        public void TakeDamage(float dmg)
        {
            Health -= dmg;
            Console.WriteLine($"Player took {dmg} damage! Health: {Health}/{MaxHealth}");

            if (Health <= 0)
            {
                Console.WriteLine("GAME OVER!");
            }
        }

        public void Move(Vector2 direction, float deltaTime)
        {
            if (direction.Length() > 0)
            {
                direction.Normalize();
                Position += direction * Speed * deltaTime;
            }
        }

        public void SwitchWeapon(WeaponAbstract newWeapon)
        {
            Weapon = newWeapon;
            Console.WriteLine($"Switched to {newWeapon.GetType().Name}");
        }

        public void UseSignatureWeapon()
        {
            if (SignatureWeapon != null)
            {
                WeaponAbstract temp = Weapon;
                Weapon = SignatureWeapon;
                Attack();
                Weapon = temp;
            }
        }
    }
}
