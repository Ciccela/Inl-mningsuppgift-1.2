using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inlämningsuppgift_1._2
{
    public class Enemy
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public int Damage { get; set; }
        public int GoldReward { get; set; }

        public Enemy(string name, int hp, int damagage, int gold) 
        {
            Name = name;
            HP = hp;
            Damage = damagage;
            GoldReward = gold;
        }
    }
}
