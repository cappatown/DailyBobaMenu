using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DailyBobaMenu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MakeMenu();
        }

        private void MakeMenu()
        {
            MenuItem[] menuItems = new MenuItem[5];
            Random random = new Random();
            double[] toppingIncrements = { 0.50, 0.75};
            string ExtraToppingPrice;

            for (int i = 0; i < 5; i++)
            {
                menuItems[i] = new MenuItem();
                if (i >= 3)
                {
                    menuItems[i].MilkTea = new string[]
                    {
                        // Two drinks out of six will be fruit tea
                        "Coconut", "Strawberry", "Mango"
                    };
                }
                menuItems[i].Generate();
            }

            item1.Text = menuItems[0].Description;
            price1.Text = menuItems[0].Price;
            item2.Text = menuItems[1].Description;
            price2.Text = menuItems[1].Price;
            item3.Text = menuItems[2].Description;
            price3.Text = menuItems[2].Price;
            item4.Text = menuItems[3].Description;
            price4.Text = menuItems[3].Price;
            item5.Text = menuItems[4].Description;
            price5.Text = menuItems[4].Price;

            // Temp MenuItem to reuse default toppings/boba for the special drink
            MenuItem baseItem = new MenuItem();
            MenuItem specialMenuItem = new MenuItem()
            {
                MilkTea = new string[] { "Chocolate", "Brown Sugar", "Honey"},
                Topping = new string[] { "Oreo", baseItem.Topping[1], baseItem.Topping[3] },
                Boba = new string[] { baseItem.Boba[0] }
            };
            specialMenuItem.Generate();
            item6.Text = specialMenuItem.Description;
            price6.Text = specialMenuItem.Price;

            // Extra topping price
            ExtraToppingPrice = toppingIncrements[random.Next(toppingIncrements.Length)].ToString("c");
            extraTopping.Text = "Add an extra topping for " + ExtraToppingPrice;

        }
    }
}