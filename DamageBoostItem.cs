using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1_OOP
{
    internal class DamageBoostItem: ItemAbstract
    {
        public float BoostAmount { get; set; }
        public float Duration { get; set; }

        public DamageBoostItem()
        {
            BoostAmount = 15f;
            Duration = 10f;
        }

        public override void ApplyEffect(Player player)
        {
            player.Damage += BoostAmount;
            Console.WriteLine($"Damage boost activated! +{BoostAmount} damage for {Duration} seconds!");
            IsActive = false;
        }
    }
}
