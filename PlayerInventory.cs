using lesson_4;
using System.Diagnostics;
using System.Xml.Linq;

internal class PlayerInventory
{

    private Item[] items = new Item[5];
    private float WeightCapacity = 30;

    public void AddItem(Item item)
    {
        float currentWeight = GetTotalWeight();
        if (item.Weight <= WeightCapacity - currentWeight)
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == null)
                {
                    items[i] = item;
                    Console.WriteLine($"Предмет '{item.Name}' добавлен в слот {i}");
                    return;
                }
            }

            Console.WriteLine("Инвентарь полон");
        }
        else
        {
            Console.WriteLine($"Инвентарь не может вместить '{item.Name}' - слишком тяжелый");
        }
    
    }

    public float GetTotalWeight()
    {
        float currentWeight = 0;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null)
            {
                currentWeight += items[i].Weight;
            }
        }

        return currentWeight;
    }
    public int GetTotalPrice()
    {
        int totalPrice = 0;
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null)
            {
                totalPrice += items[i].Price;
            }
        }
        return totalPrice;
    }

    public void ShowAllItems()
    {
        bool flag = false;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null)
            {
                flag = true;
                Console.WriteLine($"--- Слот {i} ---");
                items[i].DisplayInfo();
            }
        }

        if (flag == false)
        {
            Console.WriteLine("Инвентарь пуст");
        }
    }

}

