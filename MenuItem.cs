using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyBobaMenu
{
    class MenuItem
    {

        public Random Randomizer = new Random();

        public string[] MilkTea = { "Rice Oolong", "Classic", "Jasmine", "Coffee", "Lavender", "Taro",
                       "Thai", "Matcha",};
        public string[] Topping = { "Egg Pudding", "Milk Foam", "Coffee Foam", "Chocolate Foam"};
        public string[] Boba = { "Tapioca", "Strawberry Popping", "Mango Crystal"};

        public string Description = "";
        public string Price;
        public string ExtraToppingPrice;

        public void Generate()
        {
            string randomMilkTea = MilkTea[Randomizer.Next(MilkTea.Length)];
            string randomTopping = Topping[Randomizer.Next(Topping.Length)];
            string randomBoba = Boba[Randomizer.Next(Boba.Length)];
            Description = randomMilkTea + " milk tea" + " with " + randomTopping + " topping " + "and " + randomBoba + " boba ";

            // Random price for drinks
            double[] increments = { 0.00, 0.25, 0.50, 0.75};
            int dollars = Randomizer.Next(3, 6);
            double cents = increments[Randomizer.Next(increments.Length)];
            double price = dollars + cents;

            Price = price.ToString("c"); // "c" format tells ToString to format value with local currency.
        }
    }
}
