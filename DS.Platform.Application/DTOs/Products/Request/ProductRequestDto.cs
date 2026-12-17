using DS.Platform.Domain.Enums;

namespace DS.Platform.Application.DTOs.Products.Request
{
    /// <summary>Formulario de un producto (plataforma que se vende con planes).</summary>
    public class ProductRequestDto
    {
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public int SortOrder { get; set; }

        public bool HasCoreLimits { get; set; } = true;
        public string? CompaniesLabel { get; set; }
        public string? UsersLabel { get; set; }
        public string? BranchesLabel { get; set; }
        public bool AllowsAi { get; set; }
        public ProductApiMode ApiMode { get; set; }
        public bool ManagesInstances { get; set; }
    }
}
