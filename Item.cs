using System;


namespace lesson_4
{
    internal class Item
    {
        public string Name
        {
            get
            {
                return name;
            }
        }
        public int Price
        {
            get
            {
                return price;
            }
        }
        public float Weight
        {
            get
            {
                return weight;
            }
        }

        private string name;
        private int price;
        private float weight;
        public Item(string name, int price, float weight)
        {
            this.name = name;
            this.price = price;
            this.weight = weight;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Цена: {price} руб.");
            Console.WriteLine($"Вес: {weight} кг");

        }

    }
}
