using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hero_VS_Enemy.Models
{
    internal class Plankton : Enemy
    {


        public int shield { get; set; }
        public Plankton(int health, int attackDamage, int shield) : base("plankton", health, attackDamage)
        {            
        }
           
    }
}

