using Hero_VS_Enemy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hero_VS_Enemy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Spongebob spongebob = new Spongebob( 10, 5);
            Batman batman = new Batman(10, 5);

            List<Hero> heroes = new List<Hero>();
            heroes.Add(spongebob);
            heroes.Add(batman);

            Enemy defaultEnemy = new Enemy("Rob", 15, 1);
            Plankton plankton = new Plankton(20, 1, 50);

            foreach (Hero hero in heroes)
            {
                while (plankton.Health > 0)
                {
                    hero.Attack(plankton);
                }
            }
            

        }
    }
}
