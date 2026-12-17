using DS.Platform.Application.Interfaces.Repositories;
using DS.Platform.Shared.Localization;
using DS.Platform.Shared.Wrapper;
using MediatR;
using Microsoft.Extensions.Localization;

namespace DS.Platform.Application.Features.Products.Commands.ChangeState
{
    /// <summary>Activa o desactiva un producto: uno inactivo no admite planes ni suscripciones nuevas (los existentes siguen).</summary>
    public class ChangeStateProductCommand : IRequest<Result<int>>
    {
        public int Id { get; set; }
    }

    internal class ChangeStateProductCommandHandler(
        IUnitOfWork<int> unitOfWork,
        IStringLocalizer<ServerCommonResources> localizer) : IRequestHandler<ChangeStateProductCommand, Result<int>>
    {
        public async Task<Result<int>> Handle(ChangeStateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await unitOfWork.Products.GetByIdAsync(request.Id);
            if (product is null || product.IsDeleted)
            {
                return await Result<int>.FailAsync(localizer["MessageQueryEmpty"]);
            }

            product.IsActive = !product.IsActive;
            await unitOfWork.Products.UpdateAsync(product);
            await unitOfWork.Commit(cancellationToken);

            return await Result<int>.SuccessAsync(product.Id, localizer["MessageUpdate"]);
        }
    }
}
