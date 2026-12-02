using F26Week12FinalExamReview.Data;
using F26Week12FinalExamReview.Models;
using Microsoft.EntityFrameworkCore;

namespace F26Week12FinalExamReview.Services
{
    public class ProductService
    {
        private ProductsContext _context;

        public ProductService(ProductsContext context)
        {
            _context = context;
        }

        public List<Category> GetCategories()
        {
            return _context.Categories.ToList();
        }

        public List<Product> GetProducts()
        {
            return _context.Products
                           .Include(p => p.Category)
                           .ToList();
        }

        public List<Product> GetProductsByName(string name)
        {
            return _context.Products
                           .Include(p => p.Category)
                           .Where(p => p.ProductName!.Contains(name))
                           .ToList();
        }

        public List<Product> GetProductsByCategory(int catId)
        {
            if (catId == 0)
                return _context.Products
                               .Include(p => p.Category)
                               .ToList();
            else
                return _context.Products
                               .Include(p => p.Category)
                               .Where(p => p.CategoryId == catId)
                               .ToList();
        }
    }
}
