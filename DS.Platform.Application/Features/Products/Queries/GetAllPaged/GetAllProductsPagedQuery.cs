using DS.Platform.Application.DTOs.Products.Response;
using DS.Platform.Application.Interfaces.Repositories;
using DS.Platform.Shared.Commons.Bases.Request;
using DS.Platform.Shared.Localization;
using DS.Platform.Shared.Wrapper;
using MediatR;
using Microsoft.Extensions.Localization;

namespace DS.Platform.Application.Features.Products.Queries.GetAllPaged
{
    public class GetAllProductsPagedQuery : IRequest<Result<IEnumerable<ProductResponseDto>>>
    {
        public BaseFiltersRequest? BaseFiltersRequest { get; set; }
    }

    internal class GetAllProductsPagedQueryHandler(
        IUnitOfWork<int> unitOfWork,
        IStringLocalizer<ServerCommonResources> localizer) : IRequestHandler<GetAllProductsPagedQuery, Result<IEnumerable<ProductResponseDto>>>
    {
        public async Task<Result<IEnumerable<ProductResponseDto>>> Handle(GetAllProductsPagedQuery request, CancellationToken cancellationToken)
        {
            var (items, total) = await unitOfWork.Products.GetAllPaginatedAsync(
                request.BaseFiltersRequest ?? new BaseFiltersRequest(), cancellationToken);

            if (!items.Any())
            {
                return await Result<IEnumerable<ProductResponseDto>>.SuccessAsync(
                    new List<ProductResponseDto>(), localizer["MessageQueryEmpty"], total);
            }

            return await Result<IEnumerable<ProductResponseDto>>.SuccessAsync(items, localizer["MessageQuery"], total);
        }
    }
}
