using DS.Platform.Application.Interfaces.Repositories;
using DS.Platform.Shared.Localization;
using DS.Platform.Shared.Wrapper;
using MediatR;
using Microsoft.Extensions.Localization;

namespace DS.Platform.Application.Features.Products.Commands.Delete
{
    /// <summary>Borrado lógico de un producto (libera su código). Solo si no tiene planes.</summary>
    public class DeleteProductCommand : IRequest<Result<int>>
    {
        public int Id { get; set; }
    }

    internal class DeleteProductCommandHandler(
        IUnitOfWork<int> unitOfWork,
        IStringLocalizer<ServerCommonResources> localizer) : IRequestHandler<DeleteProductCommand, Result<int>>
    {
        public const string InUseMessage = "El producto tiene planes: desactívelo en lugar de eliminarlo.";

        public async Task<Result<int>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await unitOfWork.Products.GetByIdAsync(request.Id);
            if (product is null || product.IsDeleted)
            {
                return await Result<int>.FailAsync(localizer["MessageQueryEmpty"]);
            }

            if (await unitOfWork.Products.HasPlansAsync(product.Id, cancellationToken))
            {
                return await Result<int>.FailAsync(InUseMessage);
            }

            await unitOfWork.Products.DeleteAsync(product);
            await unitOfWork.Commit(cancellationToken);

            return await Result<int>.SuccessAsync(product.Id, localizer["MessageDelete"]);
        }
    }
}
