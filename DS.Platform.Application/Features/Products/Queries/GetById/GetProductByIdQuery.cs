using DS.Platform.Application.DTOs.Products.Response;
using DS.Platform.Application.Interfaces.Repositories;
using DS.Platform.Application.Mappings.Products;
using DS.Platform.Shared.Localization;
using DS.Platform.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace DS.Platform.Application.Features.Products.Queries.GetById
{
    public class GetProductByIdQuery : IRequest<Result<ProductResponseDto>>
    {
        public int Id { get; set; }
    }

    internal class GetProductByIdQueryHandler(
        IUnitOfWork<int> unitOfWork,
        IStringLocalizer<ServerCommonResources> localizer) : IRequestHandler<GetProductByIdQuery, Result<ProductResponseDto>>
    {
        public async Task<Result<ProductResponseDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            // GetAllQueryable ya filtra los borrados.
            var product = await unitOfWork.Products.GetAllQueryable().AsNoTracking()
                .Where(p => p.Id == request.Id)
                .Select(ProductMappings.ToResponse)
                .FirstOrDefaultAsync(cancellationToken);
            if (product is null)
            {
                return await Result<ProductResponseDto>.FailAsync(localizer["MessageQueryEmpty"]);
            }

            return await Result<ProductResponseDto>.SuccessAsync(product);
        }
    }
}
