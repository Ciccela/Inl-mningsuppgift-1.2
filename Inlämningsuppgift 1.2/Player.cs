using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inlämningsuppgift_1._2
{
    public class Player
    {
       public string Name { get; set; }
       public string Class { get; set; }
       public int HP { get; set; }
       public int MaxHP { get; set; }
       public int Damage { get; set; }
       public int Gold { get; set; }
       public int Mana { get; set; }
        
        public Player(string name, string playerClass) 
        {
            Name = name; 
            Class = playerClass;

            if (playerClass.ToLower() == "warrior")
            {
                MaxHP = 70;
                HP = 70;
                Damage = 10;
                Mana = 50;
            }
            else //Mage
            {
                MaxHP = 70;
                HP = 70; 
                Damage= 10;
                Mana = 50;
            }

            Gold = 0; 
        }
        public void ShowStatus() 
        {
            Console.WriteLine($"{Name} the {Class} | HP: {HP}/{MaxHP} | Damage: {Damage} | Mana: {Mana} | Gold: {Gold}");
        }
    }
}
