using Console_App;

Manager<Product> productManager = new Manager<Product>();
productManager.Add(new Product { Id = 1, Name = "Laptop", Price = 1500 });
productManager.Add(new Product { Id = 2, Name = "Phone", Price = 800 });
productManager.Add(new Product { Id = 1, Name = "Monitor", Price = 300 });
Console.WriteLine(" Available Products ");
foreach (var p in productManager.GetAll())
{
    Console.WriteLine(p);
}
productManager.Update(new Product { Id = 2, Name = "Smart Phone", Price = 950 });
var found = productManager.GetById(2);
if (found != null) Console.WriteLine($"Found Product: {found.Name}");
productManager.Remove(1);
Console.WriteLine("Post-Deletion List");
productManager.GetAll().ForEach(p => Console.WriteLine(p));