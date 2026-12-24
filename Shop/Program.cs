using Shop;

using var db = new ShopContext();
Console.WriteLine(db.Model.GetEntityTypes().Count() + " tables");
