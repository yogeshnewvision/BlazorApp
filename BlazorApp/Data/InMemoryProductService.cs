namespace BlazorApp.Data
{
    public class InMemoryProductService : IProductService
    {
        private readonly List<Product> _products;

        public InMemoryProductService()
        {
            // fake data
            _products = new List<Product>
            {
                new Product { Name = "Acme Widget", Description = "Multi-purpose widget", Price = 19.99m, InStock = true, CreatedAt = DateTime.UtcNow.AddDays(-10) },
                new Product { Name = "Blue Gizmo", Description = "Useful gizmo for devs", Price = 49.50m, InStock = true, CreatedAt = DateTime.UtcNow.AddDays(-5) },
                new Product { Name = "Legacy Part", Description = "Replacement part", Price = 5.00m, InStock = false, CreatedAt = DateTime.UtcNow.AddDays(-30) }
            };
        }

        public Task AddAsync(Product product)
        {
            if (product.Id == Guid.Empty) product.Id = Guid.NewGuid();
            product.CreatedAt = DateTime.UtcNow;
            _products.Add(product);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);
            if (existing != null) _products.Remove(existing);
            return Task.CompletedTask;
        }

        public Task<List<Product>> GetAllAsync()
        {
            // return a copy to avoid accidental external modification
            return Task.FromResult(_products.Select(p => p).ToList());
        }

        public Task<Product?> GetByIdAsync(Guid id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task UpdateAsync(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.Price = product.Price;
                existing.InStock = product.InStock;
                // keep CreatedAt
            }
            return Task.CompletedTask;
        }
    }
}