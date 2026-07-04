using System.Runtime.CompilerServices;

namespace Shopping_Project
{
    internal class Program
    {
        static public List<string> cartlist = new List<string>();
        static public Dictionary<string, decimal> itemPrices = new Dictionary<string, decimal>()
        {
            { "Apple", 0.5m },
            { "Banana", 0.3m },
            { "Orange", 0.7m },
            { "Milk", 1.2m },
            { "Bread", 1.5m }
        };
        static Stack<List<string>> actions = new Stack<List<string>>();
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Shopping Cart Application ");
            while (true)
            {
                Console.WriteLine("Please Choose Number From Option ");
                Console.WriteLine("1.Add Item To Cart");
                Console.WriteLine("2.View Cart");
                Console.WriteLine("3.Remove Item From Cart");
                Console.WriteLine("4.Checkout");
                Console.WriteLine("5.Undo Last Action");
                Console.WriteLine("6.Exit");
                int option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        // Add item to cart
                        AddItems();
                        break;
                    case 2:
                        // View cart
                        ViewCart();
                        break;
                    case 3:
                        // Remove item from cart
                        RemoveItems();
                        break;
                    case 4:
                        // Checkout
                        Checkout();
                        break;
                    case 5:
                        // Undo last action
                        UndoLastAction();
                        break;
                    case 6:
                        // Exit
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }

        }

        private static void AddItems()
        {
            Console.WriteLine("Available items:");
            foreach (var item in itemPrices.Keys)
            {
                Console.WriteLine($"- {item}: ${itemPrices[item]}");
            }

            Console.Write("Enter the name of the item  to add to the cart: ");
            string itemName = Console.ReadLine();

            if (itemPrices.ContainsKey(itemName))
            {
                cartlist.Add(itemName);
                actions.Push(new List<string>(cartlist)); // Save the current state of the cart for undo functionality
                Console.WriteLine($"{itemName} has been added to the cart.");
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
        }

        private static void UndoLastAction()
        {
            if (actions.Any())
            {
                string lastactions = actions.Pop().LastOrDefault();
                Console.WriteLine($"Last action undone: {lastactions}");
                var acctionarray =lastactions.Split();
                if(lastactions.Contains("added"))
                    {
                    cartlist.Remove(acctionarray[1]);
                }
                else if(lastactions.Contains("removed"))
                {
                    cartlist.Add(acctionarray[1]);
                }
                else
                {
                    Console.WriteLine("No actions to undo.");
                }
              
            }
           

        }

        private static void Checkout()
        {
            if (cartlist.Any())
            {
                double totalprice = 0;
                Console.WriteLine("Your cart contains:");
                var itempricecollection = GetCartPrice();
                foreach (var item in itempricecollection)
                {
                    totalprice += (double)item.Item2;
                }
                Console.WriteLine($"Total price of items in the cart: ${totalprice}");
                cartlist.Clear();
             
            }
            else
            {
                Console.WriteLine("Your cart is empty.");
            }

        }

        private static void RemoveItems()
        {
            ViewCart();
            if (cartlist.Any())
            {

                Console.WriteLine("Enter the name of the item to remove from the cart: ");
            }
            string itemName = Console.ReadLine();
            if (cartlist.Contains(itemName))
            {
                cartlist.Remove(itemName);
                actions.Push(new List<string>(cartlist)); // Save the current state of the cart for undo functionality
                Console.WriteLine($"{itemName} has been removed from the cart.");
            }
            else
            {
                Console.WriteLine("Item not found in the cart.");
            }

        }

        private static void ViewCart()
        {
            Console.WriteLine("Your shopping cart contains:");
            if (cartlist.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
            }
            else
            {
                var itempricecollection = GetCartPrice();
                foreach (var item in itempricecollection)
                {
                    Console.WriteLine($"-Item :  {item.Item1} , Price : {item.Item2}");
                }
            }
        }
        private static IEnumerable <Tuple<string, decimal>> GetCartPrice()
        {
            var CartPrices = new List<Tuple<string, decimal>>();
            foreach (var item in cartlist)
            {
                decimal price = 0;
                bool founditem = itemPrices.TryGetValue(item, out price);
                if (founditem)
                {
                    CartPrices.Add(new Tuple<string, decimal>(item, price));

                }
            }
            return CartPrices;
        }
    }
}