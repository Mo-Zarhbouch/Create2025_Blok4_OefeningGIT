using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hero_VS_Enemy.Models
{
    internal class Spongebob : Hero
    {
        public Spongebob(int health, int attackDamage) : base("Spongebob", health, attackDamage)
        {
        }


        public override void Attack(Enemy enemy)
        {
            Console.WriteLine($"{this.Name} super burger attack");
            Console.WriteLine($"{enemy.Name} receives {this.AttackDamage * 2} damage from {this.Name}");
            
            enemy.ReceiveDamage(this.AttackDamage * 2);
        }
    }
}
