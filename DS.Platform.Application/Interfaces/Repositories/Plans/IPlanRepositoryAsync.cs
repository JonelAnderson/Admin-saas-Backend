using DS.Platform.Application.DTOs.Plans.Response;
using DS.Platform.Domain.Entities.Billing;
using DS.Platform.Shared.Commons.Bases.Request;

namespace DS.Platform.Application.Interfaces.Repositories.Plans
{
    public interface IPlanRepositoryAsync : IGenericRepositoryAsync<Plan, int>
    {
        /// <summary>Página del listado ya proyectada al DTO, ordenada por el orden del producto, el orden del plan y el nombre.</summary>
        Task<(IEnumerable<PlanResponseDto>, int)> GetAllPaginatedAsync(BaseFiltersRequest filters, int? productId, CancellationToken cancellationToken);

        /// <summary>Planes activos para combos (de un producto o de todos).</summary>
        Task<IEnumerable<PlanSelectResponseDto>> GetSelectAsync(int? productId, CancellationToken cancellationToken);

        /// <summary>true si ningún otro plan no borrado del producto usa el código (sin distinguir mayúsculas).</summary>
        Task<bool> IsUniqueCodeAsync(int productId, string code, int? excludeId, CancellationToken cancellationToken);
    }
}
