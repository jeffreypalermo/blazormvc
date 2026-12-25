namespace Sample.Shared.Models
{
    public class Product
    {
        public Product(int id, string name, decimal price, string category)
        { Id = id; Name = name; Price = price; Category = category; }
        public int Id { get; }
        public string Name { get; }
        public decimal Price { get; }
        public string Category { get; }
    }
}
