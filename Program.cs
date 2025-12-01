using lesson_4;
using System;
using System.Diagnostics;
using System.Xml.Linq;

namespace lesson_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Item hammerdrill = new Item("Супер пефоратор 3000", 50000000, 10f);
            Item chandelier = new Item("Люстра", 4000, 6f);
            Item[] items = new Item[2];

            items[0] = new Item("Меч", 500, 10f); 
            items[1] = new Item("Щит", 300, 15f);

            Console.WriteLine("Первый предмет:");
            items[0].DisplayInfo();

            Console.WriteLine("\nВторой предмет:");
            items[1].DisplayInfo();


            Player player = Player.CreatePlayer();

            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - Добавить предмет в инвентарь");
                Console.WriteLine("2 - Показать инвентарь");
                Console.WriteLine("3 - Показать общий вес");
                Console.WriteLine("4 - Показать общую стоимость");
                Console.WriteLine("5 - Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        additem(player);
                        break;
                    case "2":
                        player.ShowInventory();
                        break;
                    case "3":
                        Console.WriteLine($"Общий вес инвентаря: {player.Inventory.GetTotalWeight()} кг");
                        break;
                    case "4":
                        Console.WriteLine($"Общая стоимость инвентаря: {player.GetInventoryValue()} руб.");
                        break;
                    case "5":
                        exit = true;
                        Console.WriteLine("Выход из программы...");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор! Попробуйте снова.");
                        break;
                }
            }
        }

       

    
        static void additem(Player player)
        {
            try
            {
                Console.WriteLine("--- Добавление нового предмета ---");

                
                string name;
                while (true)
                {
                    Console.Write("Введите название предмета: ");
                    name = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Название не может быть пустым! Попробуйте снова.");
                    }
                    else if (name.Length > 50)
                    {
                        Console.WriteLine("Название слишком длинное! Максимум 50 символов.");
                    }
                    else
                    {
                        break;
                    }
                }

                
                int price;
                while (true)
                {
                    Console.Write("Введите цену предмета: ");
                    string priceInput = Console.ReadLine();

                    if (int.TryParse(priceInput, out price) && price >= 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Неверный формат цены!");
                    }
                }

             
                float weight;
                while (true)
                {
                    Console.Write("Введите вес предмета (кг): ");
                    string weightInput = Console.ReadLine();

                    if (float.TryParse(weightInput, out weight) && weight > 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Неверный формат веса! Введите положительное число.");
                    }
                }

               
                Item newItem = new Item(name, price, weight);
                player.PickUpItem(newItem);
            }
            catch
            {
                Console.WriteLine($"Произошла ошибка при добавлении предмета");
            }
        }
    }
}