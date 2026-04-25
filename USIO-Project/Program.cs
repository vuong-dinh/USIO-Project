namespace OrderParser
    {
        class Program
        {
            static void Main(string[] args)
            {
                Orders orders = new Orders();

                string filepath = string.Empty;
                while (true)
                {
                    //Prompt user for file path
                    Console.WriteLine("Enter file path: ");
                    filepath = (Console.ReadLine().Trim('"'));
                    
                    //Check if file exists
                    if (File.Exists(filepath))
                        break;

                    Console.WriteLine($"File not found. Please try again.");
                }
                orders.ParseFile(filepath);

                string cont = "Y";
                while (cont == "Y")
                {
                    //Prompt user for order number
                    Console.WriteLine("\n===================================================");
                    Console.WriteLine("                Enter Order Number");
                    Console.WriteLine("===================================================");
                    string OrderNumInput = Console.ReadLine();

                    //Check if OrderNumInput exists within OrderList
                    var order = orders.OrderList.FirstOrDefault(item => item.Header?.OrderNumber == OrderNumInput);

                    if (order != null) //Check whether FirstOrDefault found matching order
                    {
                        //Print header details
                        Console.WriteLine("\n===================================================");
                        Console.WriteLine($"Order #:     {order.Header.OrderNumber}");
                        Console.WriteLine($"Status:      {(order.IsValid ? "SUCCESS" : "ERROR")}");
                        if (!order.IsValid)
                            Console.WriteLine($"Errors:      {order.ErrorMessages}");
                        Console.WriteLine($"Customer:    {order.Header.CustomerName}");
                        Console.WriteLine($"Date:        {order.Header.OrderDate}");
                        Console.WriteLine($"Total items: {order.Header.TotalItems}");
                        Console.WriteLine($"Total Cost:  {order.Header.TotalCost:C2}");
                        
                        //Print address details
                        if (order.Address != null) //Check if 200 identifier exists
                        {
                            Console.WriteLine($"Address:     {order.Address.Address1}");
                            if (!string.IsNullOrEmpty(order.Address.Address2))
                                Console.WriteLine($"             {order.Address.Address2}");
                            Console.WriteLine($"             {order.Address.City}");
                            Console.WriteLine($"             {order.Address.State}, {order.Address.Zip}");
                        }

                        //Print line items
                        Console.WriteLine("Line Item(s)");
                        foreach (var item in order.LineItems)
                            Console.WriteLine($"  [{item.LineNumber}] {item.Description} @ {item.CostEach:C2} | Qty:{item.Quantity} | Total:{item.TotalCost:C2}");

                        //Print boolean status from order header
                        Console.WriteLine($"\nPaid: {order.Header.Paid}");
                        Console.WriteLine($"Shipped: {order.Header.Shipped}");
                        Console.WriteLine($"Completed: {order.Header.Completed}");
                        Console.WriteLine("===================================================\n");

                        //Prompt user to continue or not
                        Console.WriteLine("Search another order?(Y/N) ");
                        cont = (Console.ReadLine().ToUpper());
                        while (cont != "Y" && cont != "N") //Check if user entered valid input (y/n)
                        {
                            Console.WriteLine("Invalid input. Please enter Y or N: ");
                            cont = (Console.ReadLine().ToUpper());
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