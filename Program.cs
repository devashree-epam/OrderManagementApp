using OrderManagementApp.Infrastructure.Services;

var customerService = new CustomerService();
var productService = new ProductService();
var orderService = new OrderService();

bool exit = false;

while (!exit)
{
    Console.WriteLine("\n==== Order Management System ====");
    Console.WriteLine("1. Add Customer");
    Console.WriteLine("2. View Customers");
    Console.WriteLine("3. Add Product");
    Console.WriteLine("4. View Products");
    Console.WriteLine("5. Create Order");
    Console.WriteLine("6. Exit");
    Console.Write("Select an option: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter Name: ");
            var name = Console.ReadLine()!;

            Console.Write("Enter Email: ");
            var email = Console.ReadLine()!;

            Console.Write("Enter Phone: ");
            var phone = Console.ReadLine()!;

            await customerService.AddCustomerAsync(name, email, phone);
            break;

        case "2":
            var customers = await customerService.GetAllCustomersAsync();
            foreach (var c in customers)
            {
                Console.WriteLine($"{c.CustomerId} - {c.FullName} - {c.Email}");
            }
            break;

        case "3":
            Console.Write("Enter Product Name: ");
            var productName = Console.ReadLine()!;

            Console.Write("Enter Price: ");
            var price = decimal.Parse(Console.ReadLine()!);

            Console.Write("Enter Stock: ");
            var stock = int.Parse(Console.ReadLine()!);

            await productService.AddProductAsync(productName, price, stock);
            break;

        case "4":
            var products = await productService.GetAllProductsAsync();
            foreach (var p in products)
            {
                Console.WriteLine($"{p.ProductId} - {p.Name} - Price: {p.Price} - Stock: {p.Stock}");
            }
            break;

        case "5":
            Console.Write("Enter Customer Id: ");
            int customerId = int.Parse(Console.ReadLine()!);

            var orderItems = new List<(int productId, int quantity)>();

            while (true)
            {
                Console.Write("Enter Product Id (or 0 to finish): ");
                int productId = int.Parse(Console.ReadLine()!);

                if (productId == 0)
                    break;

                Console.Write("Enter Quantity: ");
                int quantity = int.Parse(Console.ReadLine()!);

                orderItems.Add((productId, quantity));
            }

            await orderService.CreateOrderAsync(customerId, orderItems);
            break;

        case "6":
            exit = true;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}