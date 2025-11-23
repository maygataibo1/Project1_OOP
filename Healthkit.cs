using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1_OOP
{
    internal class Healthkit : ItemAbstract
    {
        public float HealAmount { get; set; }

        public Healthkit()
        {
            HealAmount = 40f;
        }

        public override void ApplyEffect(Player player)
        {
            player.Health = Math.Min(player.Health + HealAmount, player.MaxHealth);
            Console.WriteLine($"You have been healed! {HealAmount}, {player.Health}/{player.MaxHealth} ");
            IsActive = false;
        }
    }
}
