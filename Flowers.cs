using System;

namespace FlowerStoreLab4
{
    public class Flowers
    {
        public int Id;
        public string Name;
        public string Category;
        public double Price;
        public int Quantity;
        public DateTime DateAdded;

        public Flowers(int id, string name, string category, double price, int quantity)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
            Quantity = quantity;
            DateAdded = DateTime.Now;
        }

        public double TotalValue()
        {
            return Price * Quantity;
        }

        public void PrintRow(int index)
        {
            Console.WriteLine(
                "{0,-4} | {1,-15} | {2,-12} | {3,8:N2} | {4,6} | {5,-10}",
                index, Name, Category, Price, Quantity, DateAdded.ToShortDateString()
            );
        }
    }
}