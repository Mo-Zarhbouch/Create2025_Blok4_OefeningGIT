using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hero_VS_Enemy.Models
{
    public class Enemy
    {
        public string Name { get; private set; }
        public int Health { get; private set; }
        public int AttackDamage { get; private set; }

        public Enemy(string name, int health, int attackDamage)
        {
            this.Name = name;
            this.Health = health;
            this.AttackDamage = attackDamage;
        }



        public void ReceiveDamage(int attackDamage)
        {

            this.Health -= attackDamage;
    

            if (this.Health <= 0)

            {
                this.Health = 0;
                Console.WriteLine($"{this.Name} has died!");

            }




        }
    }
}
