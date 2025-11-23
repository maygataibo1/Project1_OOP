using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1_OOP
{
    internal class ExperienceOrb : ItemAbstract
    {
        public int ExpValue { get; set; }

        public ExperienceOrb()
        {
            ExpValue = 10;
        }

        public override void ApplyEffect(Player player)
        {
            player.GainEXP(ExpValue);
            IsActive = false;
        }
    }
}
