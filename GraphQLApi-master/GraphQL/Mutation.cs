using GraphQLApi.Data;
using GraphQLApi.Models;
using HotChocolate;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace GraphQLApi.GraphQL
{
    public class Mutation
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

        public Mutation(IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<Product> AddProduct(string name, decimal price)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var product = new Product { Name = name, Price = price };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            return product;
        }

        public async Task<Product> UpdateProduct(int id, string name, decimal price)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var product = await context.Products.FindAsync(id);
            if (product == null) return null;

            product.Name = name;
            product.Price = price;
            await context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var product = await context.Products.FindAsync(id);
            if (product == null) return false;

            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
