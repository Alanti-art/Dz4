using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson_4
{
    internal class Player
    {
        public string Name;
        public PlayerInventory Inventory;

        public Player(string name)
        {
            Name = name;
            Inventory = new PlayerInventory();
        }

        public void PickUpItem(Item item)
        {
            Console.WriteLine($"{Name} пытается поднять {item.Name}...");
            Inventory.AddItem(item);
        }

        public void ShowInventory()
        {
            Console.WriteLine($"=== ИНВЕНТАРЬ ИГРОКА {Name} ===");
            Console.WriteLine($"Общий вес: {Inventory.GetTotalWeight()} кг");
            Console.WriteLine($"Общая стоимость: {GetInventoryValue()} руб.");
            Console.WriteLine("Список предметов:");

            Inventory.ShowAllItems();
        }

        public int GetInventoryValue()
        {
            return Inventory.GetTotalPrice();
        }

        public static Player CreatePlayer()
        {
            Console.WriteLine("--- СОЗДАНИЕ ПЕРСОНАЖА ---");

            string name;
            while (true)
            {
                Console.Write("Введите имя персонажа: ");
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Имя не может быть пустым! Попробуйте снова.");
                }
                break;
            }

            Player player = new Player(name);
            Console.WriteLine($" Персонаж '{name}' создан успешно!");
            return player;
        }

    }
}
