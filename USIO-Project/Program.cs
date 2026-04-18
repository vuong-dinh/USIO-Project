namespace OrderParser
{
    //Store order header info
    public class OrderHeader
    {
        public string OrderNumber { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public bool Paid { get; set; }
        public bool Shipped { get; set; }
        public bool Completed { get; set; }
    }

    //Store order address
    public class OrderAddress
    {
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
    }

    //Store order details
    public class OrderDetails
    {
        public int LineNumber { get; set; }
        public int Quantity { get; set; }
        public decimal CostEach { get; set; }
        public decimal TotalCost { get; set; }
        public string Description { get; set; }
    }

    //Store all order info and errors
    public class Order
    {
        public OrderHeader Header { get; set; }
        public OrderAddress Address { get; set; }
        public List<OrderDetails> LineItems { get; set; } = new List<OrderDetails>();
        public bool IsValid { get; set; } = true;
        public string ErrorMessages { get; set; } = string.Empty;

        public void AddError(string msg)
        {
            IsValid = false;
            ErrorMessages = string.IsNullOrEmpty(ErrorMessages)
                ? msg
                : ErrorMessages + "; " + msg;
        }
    }

    //Create order list and parse file
    public class Orders
    {
        public List<Order> OrderList { get; private set; } = new List<Order>();
        public List<Order> OrderNumList { get; private set; } = new List<Order>();

        public void ParseFile(string filePath)
        {
            OrderList.Clear();
            Order current = null;

            foreach (string line in File.ReadAllLines(filePath))
            {
                switch (line.Substring(0, 3))
                {
                    case "100":
                        //create new order and add to order list
                        current = new Order();
                        OrderList.Add(current);
                        current.Header = new OrderHeader
                        {
                            OrderNumber = line.Substring(3, 10).Trim(),
                            TotalItems = TryInt(line.Substring(13, 5), "TotalItems", current),
                            TotalCost = TryDecimal(line.Substring(18, 10), "TotalCost", current),
                            OrderDate = TryDate(line.Substring(28, 19), current),
                            CustomerName = line.Substring(47, 50).Trim(),
                            CustomerPhone = line.Substring(97, 30).Trim(),
                            CustomerEmail = line.Substring(127, 50).Trim(),
                            Paid = line[177] == '1',
                            Shipped = line[178] == '1',
                            Completed = line[179] == '1'
                        };
                        break;

                    case "200":
                        current.Address = new OrderAddress
                        {
                            Address1 = line.Substring(3, 50).Trim(),
                            Address2 = line.Substring(53, 50).Trim(),
                            City = line.Substring(103, 50).Trim(),
                            State = line.Substring(153, 2).Trim(),
                            Zip = line.Substring(155, 10).Trim()
                        };
                        break;

                    case "300":
                        current.LineItems.Add(new OrderDetails
                        {
                            LineNumber = TryInt(line.Substring(3, 2), "LineNumber", current),
                            Quantity = TryInt(line.Substring(5, 5), "Quantity", current),
                            CostEach = TryDecimal(line.Substring(10, 10), "CostEach", current),
                            TotalCost = TryDecimal(line.Substring(20, 10), "TotalCost", current),
                            Description = line.Substring(30, 50).Trim()
                        });
                        break;
                }
            }
        }

        //Error check and store
        private int TryInt(string text, string field, Order order)
        {
            if (int.TryParse(text.Trim(), out int result))
            {
                return result;
            }
            order.AddError($"Invalid {field} '{text.Trim()}'");
            return 0;
        }

        private decimal TryDecimal(string text, string field, Order order)
        {
            if (decimal.TryParse(text.Trim(), out decimal result)) return result;
            order.AddError($"Invalid {field} '{text.Trim()}'");
            return 0;
        }

        private DateTime TryDate(string text, Order order)
        {
            if (DateTime.TryParseExact(text.Trim(), "MM/dd/yyyy HH:mm:ss", null,
                System.Globalization.DateTimeStyles.None, out DateTime result)) return result;
            order.AddError($"Invalid OrderDate '{text.Trim()}'");
            return DateTime.MinValue;
        }

    }

    //Main output
    class Program
    {
        static void Main(string[] args)
        {
            Orders orders = new Orders();
            Console.WriteLine("Enter file path: ");
            string filepath = Console.ReadLine().Trim('"');
            orders.ParseFile(filepath);

            string cont = "Y";
            while (cont == "Y")
            {
                //Prompt user for order #
                Console.WriteLine("\n===================================================");
                Console.WriteLine("                Enter Order Number");
                Console.WriteLine("===================================================");
                string OrderNumInput = Console.ReadLine();

                //Search order #
                var order = orders.OrderList.FirstOrDefault(item => item.Header.OrderNumber == OrderNumInput);

                if (order != null)
                {   
                    //Header
                    Console.WriteLine("\n===================================================");
                    Console.WriteLine($"Order #:     {order.Header.OrderNumber}");
                    Console.WriteLine($"Status:      {(order.IsValid ? "SUCCESS" : "ERROR")}");
                    if (!order.IsValid)
                        Console.WriteLine($"Errors:      {order.ErrorMessages}");
                    Console.WriteLine($"Customer:    {order.Header.CustomerName}");
                    Console.WriteLine($"Date:        {order.Header.OrderDate}");
                    Console.WriteLine($"Total items: {order.Header.TotalItems}");
                    Console.WriteLine($"Total Cost:  {order.Header.TotalCost:C2}");
                    //Address
                    Console.WriteLine($"Address:     {order.Address.Address1}");
                    if (!string.IsNullOrEmpty(order.Address.Address2))
                        Console.WriteLine($"             {order.Address.Address2}");
                    Console.WriteLine($"             {order.Address.City} \n             {order.Address.State}, {order.Address.Zip}");
                    //Line items
                    Console.WriteLine("Line Item(s)");
                    foreach (var item in order.LineItems)
                        Console.WriteLine($"  [{item.LineNumber}] {item.Description} @ {item.CostEach:C2} | Qty:{item.Quantity} | Total:{item.TotalCost:C2}");
                    //Boolean
                    Console.WriteLine($"\nPaid: {order.Header.Paid}");
                    Console.WriteLine($"Shipped: {order.Header.Shipped}");
                    Console.WriteLine($"Completed: {order.Header.Completed}");
                    Console.WriteLine("===================================================\n");
                   
                    //Prompt user to continue or not
                    Console.WriteLine("Search another order?(Y/N) ");
                    cont = Console.ReadLine().ToUpper();
                    while (cont != "Y" && cont != "N")
                    {
                        Console.WriteLine("Invalid input. Please enter Y or N: ");
                        cont = Console.ReadLine();
                    }
                }
                else
                {
                    Console.WriteLine("***Order Not Found. Try Again.***\n");
                }
            }
        }
    }
}