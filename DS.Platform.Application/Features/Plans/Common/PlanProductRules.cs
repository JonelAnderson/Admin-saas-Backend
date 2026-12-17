using DS.Platform.Application.DTOs.Plans.Request;
using DS.Platform.Domain.Entities.Billing;
using DS.Platform.Domain.Enums;

namespace DS.Platform.Application.Features.Plans.Common
{
    /// <summary>
    /// Lo que un plan puede llevar depende de su producto (banderas del catálogo): límites de empresas, usuarios y sucursales, IA y
    /// API SUNAT. Devuelve el primer error del formulario frente al producto, o null si es coherente.
    /// </summary>
    public static class PlanProductRules
    {
        public const string ProductNotFoundMessage = "El producto no existe.";
        public const string ProductInactiveMessage = "El producto está inactivo: elija un producto activo.";

        public static string? Validate(PlanRequestDto dto, Product product)
        {
            if (!product.HasCoreLimits && (dto.MaxCompanies.HasValue || dto.MaxUsers.HasValue || dto.MaxBranches.HasValue))
            {
                return $"Un plan de {product.Name} no lleva límites de {product.CompaniesLabel.ToLowerInvariant()}, "
                       + $"{product.UsersLabel.ToLowerInvariant()} ni {product.BranchesLabel.ToLowerInvariant()}.";
            }
            if (dto.IncludesAi && !product.AllowsAi)
            {
                return $"Un plan de {product.Name} no incluye IA.";
            }

            var hasApiPlan = !string.IsNullOrWhiteSpace(dto.ApiPlanSlug);
            switch (product.ApiMode)
            {
                case ProductApiMode.None:
                    if (hasApiPlan || dto.MaxIssuers.HasValue || dto.MaxDocumentsPerMonth.HasValue)
                    {
                        return $"Un plan de {product.Name} no incluye la API SUNAT.";
                    }
                    break;
                case ProductApiMode.Own:
                    if (!hasApiPlan)
                    {
                        return "Indique el plan de la API SUNAT que se aplica (free, pro o business).";
                    }
                    break;
                default:
                    if (!hasApiPlan && dto.MaxIssuers.HasValue)
                    {
                        return "Un plan sin API SUNAT incluida no lleva límite de empresas emisoras.";
                    }
                    if (!hasApiPlan && dto.MaxDocumentsPerMonth.HasValue)
                    {
                        return "Un plan sin API SUNAT incluida no lleva límite de comprobantes por mes.";
                    }
                    break;
            }
            return null;
        }
    }
}
