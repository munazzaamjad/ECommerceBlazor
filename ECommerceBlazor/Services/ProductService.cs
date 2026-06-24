using ECommerceBlazor.Models;

namespace ECommerceBlazor.Services
{
    public class ProductService
    {
        private readonly List<Product> _products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Premium Wireless Headphones",
                Description = "Studio-quality sound with active noise cancellation and 30-hour battery life.",
                Price = 12999.00m,
                Category = "Electronics",
                // Over-ear wireless headphones — matches description perfectly
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&h=300&fit=crop"
            },
            new Product
            {
                Id = 2,
                Name = "Mechanical Gaming Keyboard",
                Description = "RGB backlit mechanical keyboard with tactile switches and anti-ghosting.",
                Price = 8499.00m,
                Category = "Electronics",
                // RGB mechanical keyboard — matches description
                ImageUrl = "https://images.unsplash.com/photo-1541140532154-b024d705b90a?w=400&h=300&fit=crop"
            },
            new Product
            {
                Id = 3,
                Name = "4K Ultra HD Monitor",
                Description = "27-inch 4K display with 144Hz refresh rate and HDR support.",
                Price = 45999.00m,
                Category = "Electronics",
                // Large desktop monitor — matches description
                ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=400&h=300&fit=crop"
            },
            new Product
            {
                Id = 4,
                Name = "Smart Fitness Watch",
                Description = "Track your health with GPS, heart rate monitor, and 7-day battery.",
                Price = 19999.00m,
                Category = "Wearables",
                // Smart fitness watch on wrist — matches description
                ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400&h=300&fit=crop"
            },
            new Product
            {
                Id = 5,
                Name = "Portable Bluetooth Speaker",
                Description = "360-degree surround sound with waterproof design and 20-hour playback.",
                Price = 5499.00m,
                Category = "Audio",
                // Compact portable bluetooth speaker — matches description
                ImageUrl = "https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=400&h=300&fit=crop"
            },
            new Product
            {
                Id = 6,
                Name = "Professional Mirrorless Camera",
                Description = "24MP full-frame sensor with 4K video recording and dual image stabilization.",
                Price = 189999.00m,
                Category = "Photography",
                // Mirrorless camera with lens — matches description
                ImageUrl = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?w=400&h=300&fit=crop"
            },
            new Product
            {
                Id = 7,
                Name = "MacBook Pro 14-inch",
                Description = "Apple MacBook Pro with M3 chip, 14-inch Liquid Retina display, 18-hour battery life and superfast performance.",
                Price = 499999.00m,
                Category = "Laptops",
                
                ImageUrl = "https://images.unsplash.com/photo-1611186871348-b1ce696e52c9?w=400&h=300&fit=crop"
            },
            new Product
            {
                Id = 8,
                Name = "Gaming Mouse",
                Description = "High-precision 16000 DPI optical sensor, 7 programmable buttons, and RGB lighting.",
                Price = 4999.00m,
                Category = "Laptops",
                // Gaming mouse with RGB — matches description
                ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=400&h=300&fit=crop"
            }
        };

        public List<Product> GetProducts() => _products;

        public Product? GetProductById(int id) => _products.FirstOrDefault(p => p.Id == id);
    }
}
