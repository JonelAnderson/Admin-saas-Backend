using DS.Platform.Application.DTOs.Products.Response;
using DS.Platform.Application.Extensions;
using DS.Platform.Application.Interfaces.Repositories.Products;
using DS.Platform.Application.Mappings.Products;
using DS.Platform.Domain.Entities.Billing;
using DS.Platform.Domain.Enums;
using DS.Platform.Infrastructure.Persistence.Contexts;
using DS.Platform.Infrastructure.Persistence.Repositories.Common;
using DS.Platform.Infrastructure.Persistence.Repository;
using DS.Platform.Shared.Commons.Bases.Request;
using Microsoft.EntityFrameworkCore;

namespace DS.Platform.Infrastructure.Persistence.Repositories.Products
{
    public class ProductRepositoryAsync : GenericRepositoryAsync<Product, int>, IProductRepositoryAsync
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<Product> _products;

        public ProductRepositoryAsync(ApplicationDbContext context) : base(context)
        {
            _context = context;
            _products = context.Set<Product>();
        }

        public async Task<(IEnumerable<ProductResponseDto>, int)> GetAllPaginatedAsync(
            BaseFiltersRequest filters, CancellationToken cancellationToken)
        {
            var query = _products.AsNoTracking().Where(x => !x.IsDeleted);

            if (!string.IsNullOrEmpty(filters.TextFilter))
            {
                query = query.WhereSearch(x => x.Name.Contains(filters.TextFilter) || x.Code.Contains(filters.TextFilter));
            }

            if (filters.StateFilter is not null)
            {
                query = filters.StateFilter switch
                {
                    0 => query.Where(x => !x.IsActive),
                    1 => query.Where(x => x.IsActive),
                    _ => query
                };
            }

            var totalRecords = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(x => x.SortOrder).ThenBy(x => x.Name).ThenBy(x => x.Id)
                .PageOf(filters)
                .Select(ProductMappings.ToResponse)
                .ToListAsync(cancellationToken);
            return (items, totalRecords);
        }

        public async Task<IEnumerable<ProductResponseDto>> GetCatalogAsync(CancellationToken cancellationToken)
            => await _products.AsNoTracking().Where(x => !x.IsDeleted)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.Name).ThenBy(x => x.Id)
                .Select(ProductMappings.ToResponse)
                .ToListAsync(cancellationToken);

        public async Task<bool> IsUniqueCodeAsync(string code, int? excludeId, CancellationToken cancellationToken)
        {
            var normalized = ProductMappings.NormalizeCode(code);
            var query = _products.Where(x => !x.IsDeleted && x.Code == normalized);
            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }

        public Task<bool> HasPlansAsync(int productId, CancellationToken cancellationToken)
            => _context.Set<Plan>().AnyAsync(x => !x.IsDeleted && x.ProductId == productId, cancellationToken);

        public Task<bool> HasOpenSubscriptionsAsync(int productId, CancellationToken cancellationToken)
            => _context.Set<Subscription>().AnyAsync(
                x => !x.IsDeleted && x.ProductId == productId && x.Status != SubscriptionStatus.Cancelled, cancellationToken);
    }
}
