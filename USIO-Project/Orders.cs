namespace OrderParser
    {
        public class Orders
        {
            public List<Order> OrderList { get; private set; } = new List<Order>();
            
            //Parses file and builds OrderHeader, OrderAddress, and OrderDetails classes
            public void ParseFile(string filePath)
            {
                OrderList.Clear();
                Order current = null; //Initialize current. Tracks current order being built

                using (var reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Length < 3) continue; //Skip short lines

                        switch (line.Substring(0, 3))
                        {
                            //Builds new order and assigns to current. Parses and stores header items in order
                            case "100":
                                current = new Order();
                                OrderList.Add(current);
                                current.Header = Order.OrderHeader.Parse(line, current);
                                break;

                            //Parses address details and adds to current order
                            case "200":
                                if (current == null) continue;
                                current.Address = Order.OrderAddress.Parse(line, current);
                                break;

                            //Parses line item(s) and adds to current order 
                            case "300":
                                if (current == null) continue;
                                current.LineItems.Add(Order.OrderDetails.Parse(line, current));
                                break;
                        }
                    }
                }
            }

            public class Order
            {
                public OrderHeader Header { get; set; }
                public OrderAddress Address { get; set; }
                public List<OrderDetails> LineItems { get; set; } = new List<OrderDetails>();
                public bool IsValid { get; set; } = true;
                public string ErrorMessages { get; set; } = string.Empty;

                //Marks order as invalid and appends error message.
                public void AddError(string msg)
                {
                    IsValid = false;
                    ErrorMessages = string.IsNullOrEmpty(ErrorMessages)
                        ? msg
                        : ErrorMessages + "; " + msg;
                }

                //Attempt to parse int. If fail, call AddError and set value to min
                private static int TryInt(string text, string field, Order order)
                   {
                    if (int.TryParse(text.Trim(), out int result)) return result;
                    order.AddError($"Invalid {field} '{text.Trim()}'");
                    return 0;
                }

                //Attempt to parse decimal. If fail, call AddError and set value to min
                private static decimal TryDecimal(string text, string field, Order order)
                {
                    if (decimal.TryParse(text.Trim(), out decimal result)) return result;
                    order.AddError($"Invalid {field} '{text.Trim()}'");
                    return 0;
                }

                //Attempt to parse DateTime. If fail, call AddError and set value to min
                private static DateTime TryDate(string text, Order order)
                {
                    if (DateTime.TryParseExact(text.Trim(), "MM/dd/yyyy HH:mm:ss", null,
                        System.Globalization.DateTimeStyles.None, out DateTime result)) return result;
                    order.AddError($"Invalid OrderDate '{text.Trim()}'");
                    return DateTime.MinValue;
                }

                public class OrderHeader
                {
                    public const int RequiredLength = 180; //Set required line length to 180 char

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

                    
                    public static OrderHeader Parse(string line, Order order)
                    {
                        if (line.Length < RequiredLength)
                        {
                            //Log error if line is too short and pad with spaces
                            order.AddError($"Header line too short ({line.Length}, expected {RequiredLength})");
                            line = line.PadRight(RequiredLength);
                        }

                        return new OrderHeader
                        {
                            OrderNumber = line.Substring(3, 10).Trim(),
                            TotalItems = TryInt(line.Substring(13, 5), "TotalItems", order),
                            TotalCost = TryDecimal(line.Substring(18, 10), "TotalCost", order),
                            OrderDate = TryDate(line.Substring(28, 19), order),
                            CustomerName = line.Substring(47, 50).Trim(),
                            CustomerPhone = line.Substring(97, 30).Trim(),
                            CustomerEmail = line.Substring(127, 50).Trim(),
                            Paid = line[177] == '1',
                            Shipped = line[178] == '1',
                            Completed = line[179] == '1'
                        };
                    }
                }

                public class OrderAddress
                {
                    public const int RequiredLength = 165; //Set required line length to 165 char

                    public string Address1 { get; set; }
                    public string Address2 { get; set; }
                    public string City { get; set; }
                    public string State { get; set; }
                    public string Zip { get; set; }

                    public static OrderAddress Parse(string line, Order order)
                    {
                        if (line.Length < RequiredLength)
                        {
                            //Log error if line is too short and pad with spaces
                            order.AddError($"Address line too short ({line.Length}, expected {RequiredLength})");
                            line = line.PadRight(RequiredLength);
                        }

                        return new OrderAddress
                        {
                            Address1 = line.Substring(3, 50).Trim(),
                            Address2 = line.Substring(53, 50).Trim(),
                            City = line.Substring(103, 50).Trim(),
                            State = line.Substring(153, 2).Trim(),
                            Zip = line.Substring(155, 10).Trim()
                        };
                    }
                }

                public class OrderDetails
                {
                    public const int RequiredLength = 80; //Set required line length to 80 char

                    public int LineNumber { get; set; }
                    public int Quantity { get; set; }
                    public decimal CostEach { get; set; }
                    public decimal TotalCost { get; set; }
                    public string Description { get; set; }

                    public static OrderDetails Parse(string line, Order order)
                    {
                        //Log error if line is too short and pad with spaces
                        if (line.Length < RequiredLength)
                        {
                            order.AddError($"Detail line too short ({line.Length}, expected {RequiredLength})");
                            line = line.PadRight(RequiredLength);
                        }

                        return new OrderDetails
                        {
                            LineNumber = TryInt(line.Substring(3, 2), "LineNumber", order),
                            Quantity = TryInt(line.Substring(5, 5), "Quantity", order),
                            CostEach = TryDecimal(line.Substring(10, 10), "CostEach", order),
                            TotalCost = TryDecimal(line.Substring(20, 10), "TotalCost", order),
                            Description = line.Substring(30, 50).Trim()
                        };
                    }
                }
            }
        }
    }