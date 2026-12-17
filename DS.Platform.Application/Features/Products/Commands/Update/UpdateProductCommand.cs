using DS.Platform.Application.DTOs.Products.Request;
using DS.Platform.Application.Features.Products.Commands.Create;
using DS.Platform.Application.Interfaces.Repositories;
using DS.Platform.Application.Mappings.Products;
using DS.Platform.Shared.Localization;
using DS.Platform.Shared.Wrapper;
using MediatR;
using Microsoft.Extensions.Localization;

namespace DS.Platform.Application.Features.Products.Commands.Update
{
    public class UpdateProductCommand : IRequest<Result<int>>
    {
        public UpdateProductRequestDto? UpdateProductRequestDto { get; set; }
    }

    internal class UpdateProductCommandHandler(
        IUnitOfWork<int> unitOfWork,
        IStringLocalizer<ServerCommonResources> localizer) : IRequestHandler<UpdateProductCommand, Result<int>>
    {
        public const string RulesInUseMessage =
            "El producto ya tiene planes: no se pueden cambiar sus límites, IA, API SUNAT ni instancias. Cambie el nombre, el icono o el orden, o cree otro producto.";

        public async Task<Result<int>> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            var dto = command.UpdateProductRequestDto!;

            var product = await unitOfWork.Products.GetByIdAsync(dto.Id);
            if (product is null || product.IsDeleted)
            {
                return await Result<int>.FailAsync(localizer["MessageQueryEmpty"]);
            }

            if (!await unitOfWork.Products.IsUniqueCodeAsync(dto.Code, dto.Id, cancellationToken))
            {
                return await Result<int>.FailAsync(CreateProductCommandHandler.DuplicateCodeMessage(dto.Code));
            }

            // Con planes creados, lo que define qué lleva un plan no cambia: los planes y suscripciones existentes quedarían inconsistentes.
            var rulesChanged = dto.HasCoreLimits != product.HasCoreLimits || dto.AllowsAi != product.AllowsAi
                               || dto.ApiMode != product.ApiMode || dto.ManagesInstances != product.ManagesInstances;
            if (rulesChanged && await unitOfWork.Products.HasPlansAsync(product.Id, cancellationToken))
            {
                return await Result<int>.FailAsync(RulesInUseMessage);
            }

            dto.ApplyTo(product);

            await unitOfWork.Products.UpdateAsync(product);
            await unitOfWork.Commit(cancellationToken);

            return await Result<int>.SuccessAsync(product.Id, localizer["MessageUpdate"]);
        }
    }
}
