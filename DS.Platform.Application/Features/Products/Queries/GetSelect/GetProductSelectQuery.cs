using DS.Platform.Application.DTOs.Products.Response;
using DS.Platform.Application.Interfaces.Repositories;
using DS.Platform.Shared.Wrapper;
using MediatR;

namespace DS.Platform.Application.Features.Products.Queries.GetSelect
{
    /// <summary>
    /// Catálogo de productos ordenado (activos e inactivos, con <c>IsActive</c>) para las pestañas, filtros y combos de planes y
    /// suscripciones: las pantallas arman sus categorías y formularios con estos datos.
    /// </summary>
    public class GetProductSelectQuery : IRequest<Result<IEnumerable<ProductResponseDto>>>
    {
    }

    internal class GetProductSelectQueryHandler(IUnitOfWork<int> unitOfWork)
        : IRequestHandler<GetProductSelectQuery, Result<IEnumerable<ProductResponseDto>>>
    {
        public async Task<Result<IEnumerable<ProductResponseDto>>> Handle(GetProductSelectQuery request, CancellationToken cancellationToken)
        {
            var items = await unitOfWork.Products.GetCatalogAsync(cancellationToken);
            return await Result<IEnumerable<ProductResponseDto>>.SuccessAsync(items);
        }
    }
}
