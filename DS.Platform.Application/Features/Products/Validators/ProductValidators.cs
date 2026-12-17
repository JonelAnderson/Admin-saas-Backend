using DS.Platform.Application.DTOs.Products.Request;
using DS.Platform.Application.Features.Products.Commands.ChangeState;
using DS.Platform.Application.Features.Products.Commands.Create;
using DS.Platform.Application.Features.Products.Commands.Delete;
using DS.Platform.Application.Features.Products.Commands.Update;
using FluentValidation;

namespace DS.Platform.Application.Features.Products.Validators
{
    /// <summary>Datos del formulario de un producto (crear y editar).</summary>
    public class ProductRequestValidator : AbstractValidator<ProductRequestDto>
    {
        public ProductRequestValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(32)
                .Matches("^[A-Za-z0-9-]+$").WithMessage("El código solo admite letras, números y guion (por ejemplo: erp, api-sunat).");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(500);
            RuleFor(x => x.Icon).MaximumLength(50)
                .Matches("^[a-z0-9 -]+$").WithMessage("El icono es el nombre de una clase feather (por ejemplo: icon-truck).")
                .When(x => !string.IsNullOrWhiteSpace(x.Icon));
            RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CompaniesLabel).MaximumLength(40);
            RuleFor(x => x.UsersLabel).MaximumLength(40);
            RuleFor(x => x.BranchesLabel).MaximumLength(40);
            RuleFor(x => x.ApiMode).IsInEnum();
        }
    }

    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.ProductRequestDto).NotNull().SetValidator(new ProductRequestValidator()!);
        }
    }

    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.UpdateProductRequestDto).NotNull().SetValidator(new ProductRequestValidator()!);
            RuleFor(x => x.UpdateProductRequestDto!.Id).GreaterThan(0).When(x => x.UpdateProductRequestDto is not null);
        }
    }

    public class ChangeStateProductCommandValidator : AbstractValidator<ChangeStateProductCommand>
    {
        public ChangeStateProductCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }

    public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
    {
        public DeleteProductCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
