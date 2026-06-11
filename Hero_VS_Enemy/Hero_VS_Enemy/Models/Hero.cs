using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hero_VS_Enemy.Models
{
    public class Hero
    {
        public string Name { get; private set; }
        public int Health { get; private set; }
        public int AttackDamage { get; private set; }

        public Hero(string name, int health, int attackDamage)
        {
            this.Name = name;
            this.Health = health;
            this.AttackDamage = attackDamage;
        }

        virtual public void Attack(Enemy enemy)
        {
            Console.WriteLine($"{enemy.Name} receives {this.AttackDamage} damage from {this.Name}");
            enemy.ReceiveDamage(this.AttackDamage);
        }
    }

}
