using ViewsApp.Models;

namespace ViewsApp.Services;

public class ProductStore
{
    private readonly List<Product> products =
    [
        new Product { Id = 1, Name = "Laptop", Description = "Ноутбук для навчання та роботи", Category = "Електроніка", Price = 25999 },
        new Product { Id = 2, Name = "Phone", Description = "Смартфон", Category = "Електроніка", Price = 14999 },
        new Product { Id = 3, Name = "Book", Description = "Навчальна книга з програмування", Category = "Книги", Price = 650 }
    ];

    private int nextId = 4;

    public List<Product> GetAll() => products;

    public Product? GetById(int id) => products.FirstOrDefault(p => p.Id == id);

    public void Add(Product product)
    {
        product.Id = nextId++;
        products.Add(product);
    }

    public bool Update(Product product)
    {
        var existing = GetById(product.Id);
        if (existing == null) return false;

        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Category = product.Category;
        existing.Price = product.Price;
        return true;
    }

    public bool Delete(int id)
    {
        var product = GetById(id);
        if (product == null) return false;
        products.Remove(product);
        return true;
    }
}
