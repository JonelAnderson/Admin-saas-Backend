using DS.Platform.Application.DTOs.Products.Response;
using DS.Platform.Domain.Entities.Billing;
using DS.Platform.Shared.Commons.Bases.Request;

namespace DS.Platform.Application.Interfaces.Repositories.Products
{
    public interface IProductRepositoryAsync : IGenericRepositoryAsync<Product, int>
    {
        /// <summary>Página del listado ya proyectada al DTO, ordenada por orden y nombre.</summary>
        Task<(IEnumerable<ProductResponseDto>, int)> GetAllPaginatedAsync(BaseFiltersRequest filters, CancellationToken cancellationToken);

        /// <summary>Catálogo completo (también inactivos) ordenado, para pestañas y combos.</summary>
        Task<IEnumerable<ProductResponseDto>> GetCatalogAsync(CancellationToken cancellationToken);

        /// <summary>true si ningún otro producto no borrado usa el código (sin distinguir mayúsculas).</summary>
        Task<bool> IsUniqueCodeAsync(string code, int? excludeId, CancellationToken cancellationToken);

        /// <summary>¿El producto tiene planes no borrados?</summary>
        Task<bool> HasPlansAsync(int productId, CancellationToken cancellationToken);

        /// <summary>¿Alguno de los planes del producto tiene suscripciones no canceladas?</summary>
        Task<bool> HasOpenSubscriptionsAsync(int productId, CancellationToken cancellationToken);
    }
}
