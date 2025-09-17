namespace Inlämningsuppgift_1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            string[] enemyNames = { "Rat", "Goblin", "Skeleton", "Bandit" };

            // 1. Start
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Choose class (Warrior/Mage): ");
            string playerClass = Console.ReadLine();

            Player player = new Player(name, playerClass);

            bool playing = true;
            while (playing && player.HP > 0)
            {
                Console.WriteLine("\n--- Menu ---");
                Console.WriteLine("1. Adventure");
                Console.WriteLine("2. Rest");
                Console.WriteLine("3. Status");
                Console.WriteLine("4. Quit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": // Adventure
                        Enemy enemy = GenerateEnemy(rnd, enemyNames);
                        Console.WriteLine($"\nYou encounter a {enemy.Name} (HP: {enemy.HP}, Damage: {enemy.Damage})!");

                        while (enemy.HP > 0 && player.HP > 0)
                        {
                            PlayerTurn(player, enemy);

                            if (enemy.HP > 0)
                            {
                                player.HP -= enemy.Damage;
                                Console.WriteLine($"{enemy.Name} hits you for {enemy.Damage} damage!");
                            }
                        }

                        if (player.HP <= 0)
                        {
                            Console.WriteLine("You have been defeated. Game Over!");
                            playing = false;
                        }
                        else if (enemy.HP <= 0)
                        {
                            player.Gold += enemy.GoldReward;
                            Console.WriteLine($"You defeated {enemy.Name} and found {enemy.GoldReward} gold! Total gold: {player.Gold}");
                        }
                        break;

                    case "2": // Rest
                        player.HP = Math.Min(player.HP + 20, player.MaxHP);
                        Console.WriteLine("You rest and recover some HP.");
                        break;

                    case "3": // Status
                        player.ShowStatus();
                        break;

                    case "4": // Quit
                        playing = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }

            Console.WriteLine("\nThanks for playing!");
        }

        // Methods

        static Enemy GenerateEnemy(Random rnd, string[] names)
        {
            string name = names[rnd.Next(names.Length)];
            int hp = rnd.Next(30, 60);
            int dmg = rnd.Next(5, 15);
            int gold = rnd.Next(5, 20);
            return new Enemy(name, hp, dmg, gold);
        }

        static void PlayerTurn(Player player, Enemy enemy)
        {
            Console.WriteLine("\n1. Attack");
            Console.WriteLine("2. Heal (Mage only)");
            Console.WriteLine("3. Run");
            Console.Write("Choose action: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                enemy.HP -= player.Damage;
                Console.WriteLine($"You attack {enemy.Name} for {player.Damage} damage!");
            }
            else if (choice == "2" && player.Class.ToLower() == "mage")
            {
                if (player.Mana >= 10)
                {
                    player.HP = Math.Min(player.MaxHP, player.HP + 20);
                    player.Mana -= 10;
                    Console.WriteLine("You heal yourself for 20 HP!");
                }
                else
                {
                    Console.WriteLine("Not enough mana!");
                }
            }
            else if (choice == "3")
            {
                Console.WriteLine("You run away!");
                enemy.HP = 0; // end battle
            
            }




        }
}
}
                
            
            
        
    

