
namespace netx 
{
    
    public static class InitOnlySetter
    {
       
        public static void TestInitOnlySetter()
        {
        Console.WriteLine("\n>>>Testing init-only setter");
        // el objeto inicializado
        Customer instance = new Customer() { Name = "Pepe", CustomerId = 2 }; 
        Console.WriteLine($"instance: ({instance.CustomerId},{instance.Name})" );

        }
    }

    internal class Customer
    {
        public int CustomerId { get; init; }
        public string? Name { get; init; }
    }

    
}
