using CoffeeShopPos.ConsoleApp.Dtos;
using CoffeeShopPos.ConsoleApp.Services;

string connectionString = "Server=.;Database=CoffeeShopDb;Trusted_Connection=True;TrustServerCertificate=True;";
var dapperService = new DapperService(connectionString);

while (true)
{
    Console.WriteLine("\n Coffee Shop Product Management System \n =====================================");
    Console.WriteLine("1. View All Products");
    Console.WriteLine("2. Search Products");
    Console.WriteLine("3. Add New Product");
    Console.WriteLine("4. Update Product");
    Console.WriteLine("5. Delete Product");
    Console.WriteLine("0. Exit");
    Console.Write("Select an option: ");

    string? choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            ViewAll(dapperService);
            break;
        case "2":
            SearchProducts(dapperService);
            break;
        case "3":
            AddProduct(dapperService);
            break;
        case "4":
            UpdateProduct(dapperService);
            break;
        case "5":
            DeleteProduct(dapperService);
            break;
        case "0":
            return;
        default:
            Console.WriteLine($"Invalid option: '{choice}'. Please try again.");
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
    Console.Clear();
}

void ViewAll(DapperService service)
{
    var products = service.GetAll();
    PrintProducts(products);
}

void SearchProducts(DapperService service)
{
    Console.Write("Enter keyword (Name or Category): ");
    string keyword = Console.ReadLine() ?? string.Empty;

    var products = service.SearchByName(keyword);
    PrintProducts(products);
}

void AddProduct(DapperService service)
{
    Console.Write("Product Name: ");
    string name = Console.ReadLine() ?? string.Empty;

    Console.Write("Category: ");
    string category = Console.ReadLine() ?? string.Empty;

    int price = ReadNonNegativeInt("Price (MMK): ");
    int stock = ReadNonNegativeInt("Stock Quantity: ");

    var product = new ProductDto
    {
        ProductName = name,
        Category = category,
        Price = price,
        StockQuantity = stock,
        IsAvailable = true
    };

    int result = service.Add(product);
    Console.WriteLine(result > 0 ? "Product added successfully." : "Failed to add product.");
}

void UpdateProduct(DapperService service)
{
    var products = service.GetAll();
    if (products.Count == 0)
    {
        Console.WriteLine("No products found.");
        return;
    }

    PrintProducts(products);
    int no = ReadNonNegativeInt("\nEnter No to update: ");

    if (no < 1 || no > products.Count)
    {
        Console.WriteLine("Invalid No.");
        return;
    }

    var existing = products[no - 1];

    Console.Write($"New Name ({existing.ProductName}): ");
    string nameInput = Console.ReadLine() ?? string.Empty;
    if (!string.IsNullOrWhiteSpace(nameInput)) existing.ProductName = nameInput;

    Console.Write($"New Category ({existing.Category}): ");
    string categoryInput = Console.ReadLine() ?? string.Empty;
    if (!string.IsNullOrWhiteSpace(categoryInput)) existing.Category = categoryInput;

    existing.Price = ReadNonNegativeInt($"New Price ({existing.Price}): ");
    existing.StockQuantity = ReadNonNegativeInt($"New Stock Quantity ({existing.StockQuantity}): ");

    int result = service.Update(existing);
    Console.WriteLine(result > 0 ? "Product updated successfully." : "Failed to update product.");
}

void DeleteProduct(DapperService service)
{
    var products = service.GetAll();
    if (products.Count == 0)
    {
        Console.WriteLine("No products found.");
        return;
    }

    PrintProducts(products);
    int no = ReadNonNegativeInt("\nEnter No to delete: ");

    if (no < 1 || no > products.Count)
    {
        Console.WriteLine("Invalid No.");
        return;
    }

    int realProductId = products[no - 1].ProductID;
    int result = service.Delete(realProductId);
    Console.WriteLine(result > 0 ? "Product deleted successfully." : "Failed to delete product.");
}

void PrintProducts(List<ProductDto> products)
{
    if (products.Count == 0)
    {
        Console.WriteLine("No products found.");
        return;
    }

    Console.WriteLine("\nNo | Name | Category | Price (MMK) | Stock");
    Console.WriteLine("----------------------------------------------");
    for (int i = 0; i < products.Count; i++)
    {
        var p = products[i];
        Console.WriteLine($"{i + 1} | {p.ProductName} | {p.Category} | {p.Price:N0} | {p.StockQuantity}");
    }
}

int ReadNonNegativeInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
        {
            return value;
        }
        Console.WriteLine("Invalid input. Please enter a number >= 0.");
    }
}