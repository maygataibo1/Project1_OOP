using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Project1_OOP
{
    public abstract class ItemAbstract
    {
        public Vector2 Position { get; set; }
        public bool IsActive { get; set; }

        public ItemAbstract()
        {
            IsActive = true;
        }

        public abstract void ApplyEffect(Player player);
    }
}
