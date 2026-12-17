using DS.Platform.Domain.Enums;

namespace DS.Platform.Application.DTOs.Products.Response
{
    /// <summary>Producto del catálogo. Lo usan la pantalla de productos y, como catálogo, las pantallas de planes y suscripciones.</summary>
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Icon { get; set; } = null!;
        public int SortOrder { get; set; }
        public bool HasCoreLimits { get; set; }
        public string CompaniesLabel { get; set; } = null!;
        public string UsersLabel { get; set; } = null!;
        public string BranchesLabel { get; set; } = null!;
        public bool AllowsAi { get; set; }
        public ProductApiMode ApiMode { get; set; }
        public bool ManagesInstances { get; set; }
        public bool IsActive { get; set; }
        /// <summary>Planes no borrados del producto (con planes no se cambian sus banderas ni se elimina).</summary>
        public int PlanCount { get; set; }
    }
}
