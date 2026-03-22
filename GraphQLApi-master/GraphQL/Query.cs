using GraphQLApi.Data;
using GraphQLApi.Models;
using HotChocolate;
using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GraphQLApi.GraphQL
{
    public class Query
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

        public Query(IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        [UseFiltering]
        [UseSorting]
        public IQueryable<Product> GetProducts()
        {
            var context = _dbContextFactory.CreateDbContext();
            return context.Products;
        }
    }
}
