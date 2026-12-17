using DS.Platform.Application.DTOs.Products.Request;
using DS.Platform.Application.Interfaces.Repositories;
using DS.Platform.Application.Mappings.Products;
using DS.Platform.Shared.Localization;
using DS.Platform.Shared.Wrapper;
using MediatR;
using Microsoft.Extensions.Localization;

namespace DS.Platform.Application.Features.Products.Commands.Create
{
    public class CreateProductCommand : IRequest<Result<int>>
    {
        public ProductRequestDto? ProductRequestDto { get; set; }
    }

    internal class CreateProductCommandHandler(
        IUnitOfWork<int> unitOfWork,
        IStringLocalizer<ServerCommonResources> localizer) : IRequestHandler<CreateProductCommand, Result<int>>
    {
        public async Task<Result<int>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            var dto = command.ProductRequestDto!;

            if (!await unitOfWork.Products.IsUniqueCodeAsync(dto.Code, null, cancellationToken))
            {
                return await Result<int>.FailAsync(DuplicateCodeMessage(dto.Code));
            }

            var product = dto.ToEntity();
            await unitOfWork.Products.AddAsync(product);
            await unitOfWork.Commit(cancellationToken);

            return await Result<int>.SuccessAsync(product.Id, localizer["MessageSave"]);
        }

        /// <summary>Mensaje del código repetido (lo comparten crear y editar).</summary>
        internal static string DuplicateCodeMessage(string code)
            => $"Ya existe un producto con el código {ProductMappings.NormalizeCode(code)}.";
    }
}
