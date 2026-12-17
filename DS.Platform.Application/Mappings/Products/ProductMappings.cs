using System.Linq.Expressions;
using DS.Platform.Application.DTOs.Products.Request;
using DS.Platform.Application.DTOs.Products.Response;
using DS.Platform.Domain.Entities.Billing;

namespace DS.Platform.Application.Mappings.Products
{
    /// <summary>Mapeo explícito de productos (sin AutoMapper).</summary>
    public static class ProductMappings
    {
        public const string DefaultIcon = "icon-box";

        public static readonly Expression<Func<Product, ProductResponseDto>> ToResponse = p => new ProductResponseDto
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name,
            Description = p.Description,
            Icon = p.Icon,
            SortOrder = p.SortOrder,
            HasCoreLimits = p.HasCoreLimits,
            CompaniesLabel = p.CompaniesLabel,
            UsersLabel = p.UsersLabel,
            BranchesLabel = p.BranchesLabel,
            AllowsAi = p.AllowsAi,
            ApiMode = p.ApiMode,
            ManagesInstances = p.ManagesInstances,
            IsActive = p.IsActive,
            PlanCount = p.Plans.Count(x => !x.IsDeleted)
        };

        /// <summary>Códigos en minúsculas y sin espacios alrededor: así se comparan y se guardan.</summary>
        public static string NormalizeCode(string code) => code.Trim().ToLowerInvariant();

        public static Product ToEntity(this ProductRequestDto dto)
        {
            var product = new Product { Code = NormalizeCode(dto.Code), Name = dto.Name.Trim() };
            CopyEditable(dto, product);
            return product;
        }

        /// <summary>Copia los datos del formulario al producto (no toca id, estado ni auditoría).</summary>
        public static void ApplyTo(this ProductRequestDto dto, Product product)
        {
            product.Code = NormalizeCode(dto.Code);
            product.Name = dto.Name.Trim();
            CopyEditable(dto, product);
        }

        private static void CopyEditable(ProductRequestDto dto, Product product)
        {
            product.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            product.Icon = string.IsNullOrWhiteSpace(dto.Icon) ? DefaultIcon : dto.Icon.Trim();
            product.SortOrder = dto.SortOrder;
            product.HasCoreLimits = dto.HasCoreLimits;
            product.CompaniesLabel = Label(dto.CompaniesLabel, "Empresas");
            product.UsersLabel = Label(dto.UsersLabel, "Usuarios");
            product.BranchesLabel = Label(dto.BranchesLabel, "Sucursales");
            product.AllowsAi = dto.AllowsAi;
            product.ApiMode = dto.ApiMode;
            product.ManagesInstances = dto.ManagesInstances;
        }

        private static string Label(string? value, string fallback) => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
    }
}
