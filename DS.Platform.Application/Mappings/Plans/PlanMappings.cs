using System.Linq.Expressions;
using DS.Platform.Application.DTOs.Plans.Request;
using DS.Platform.Application.DTOs.Plans.Response;
using DS.Platform.Domain.Entities.Billing;
using DS.Platform.Domain.Enums;

namespace DS.Platform.Application.Mappings.Plans
{
    /// <summary>
    /// Mapeo explícito de planes (sin AutoMapper), módulo de referencia de la consola.
    /// Consultas: proyecciones <see cref="Expression"/> que EF traduce a SQL (solo las columnas del DTO). Commands: el DTO se
    /// copia a la entidad campo por campo; estado y auditoría los pone el handler / el contexto. Los límites que no aplican al
    /// producto se guardan vacíos.
    /// </summary>
    public static class PlanMappings
    {
        public static readonly Expression<Func<Plan, PlanResponseDto>> ToResponse = p => new PlanResponseDto
        {
            Id = p.Id,
            ProductId = p.ProductId,
            ProductName = p.Product != null ? p.Product.Name : string.Empty,
            HasCoreLimits = p.Product != null && p.Product.HasCoreLimits,
            CompaniesLabel = p.Product != null ? p.Product.CompaniesLabel : "Empresas",
            UsersLabel = p.Product != null ? p.Product.UsersLabel : "Usuarios",
            BranchesLabel = p.Product != null ? p.Product.BranchesLabel : "Sucursales",
            Code = p.Code,
            Name = p.Name,
            Description = p.Description,
            MonthlyPrice = p.MonthlyPrice,
            YearlyPrice = p.YearlyPrice,
            Currency = p.Currency,
            TrialDays = p.TrialDays,
            SortOrder = p.SortOrder,
            MaxCompanies = p.MaxCompanies,
            MaxUsers = p.MaxUsers,
            MaxBranches = p.MaxBranches,
            IncludesAi = p.IncludesAi,
            ApiPlanSlug = p.ApiPlanSlug,
            MaxIssuers = p.MaxIssuers,
            MaxDocumentsPerMonth = p.MaxDocumentsPerMonth,
            IsActive = p.IsActive
        };

        public static readonly Expression<Func<Plan, PlanSelectResponseDto>> ToSelect = p => new PlanSelectResponseDto
        {
            Id = p.Id,
            ProductId = p.ProductId,
            Code = p.Code,
            Name = p.Name,
            MonthlyPrice = p.MonthlyPrice,
            Currency = p.Currency
        };

        /// <summary>Códigos en mayúsculas y sin espacios alrededor: así se comparan y se guardan.</summary>
        public static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();

        /// <summary>Plan nuevo con los datos del formulario; <paramref name="product"/> es el producto elegido (dicta qué límites se guardan).</summary>
        public static Plan ToEntity(this PlanRequestDto dto, Product product)
        {
            var plan = new Plan { ProductId = product.Id, Product = product, Code = NormalizeCode(dto.Code), Name = dto.Name.Trim() };
            CopyEditable(dto, plan, product);
            return plan;
        }

        /// <summary>Copia los datos editables del formulario al plan (no toca id, estado ni auditoría).</summary>
        public static void ApplyTo(this PlanRequestDto dto, Plan plan, Product product)
        {
            plan.ProductId = product.Id;
            plan.Product = product;
            plan.Code = NormalizeCode(dto.Code);
            plan.Name = dto.Name.Trim();
            CopyEditable(dto, plan, product);
        }

        private static void CopyEditable(PlanRequestDto dto, Plan plan, Product product)
        {
            plan.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            plan.MonthlyPrice = dto.MonthlyPrice;
            plan.YearlyPrice = dto.YearlyPrice;
            plan.Currency = dto.Currency.Trim().ToUpperInvariant();
            plan.TrialDays = dto.TrialDays;
            plan.SortOrder = dto.SortOrder;

            var coreLimits = product.HasCoreLimits;
            plan.MaxCompanies = coreLimits ? dto.MaxCompanies : null;
            plan.MaxUsers = coreLimits ? dto.MaxUsers : null;
            plan.MaxBranches = coreLimits ? dto.MaxBranches : null;
            plan.IncludesAi = product.AllowsAi && dto.IncludesAi;
            // La API SUNAT: el producto sin API no la lleva; el producto de la API siempre; los demás solo si la incluyen (plan de la API indicado).
            plan.ApiPlanSlug = product.ApiMode == ProductApiMode.None || string.IsNullOrWhiteSpace(dto.ApiPlanSlug)
                ? null : dto.ApiPlanSlug.Trim().ToLowerInvariant();
            var hasApi = product.ApiMode == ProductApiMode.Own || plan.ApiPlanSlug is not null;
            plan.MaxIssuers = hasApi ? dto.MaxIssuers : null;
            plan.MaxDocumentsPerMonth = hasApi ? dto.MaxDocumentsPerMonth : null;
        }
    }
}
