namespace DS.Platform.Application.DTOs.Plans.Response
{
    public class PlanResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        /// <summary>Nombre del producto (ERP, API SUNAT, Académico…), para mostrar.</summary>
        public string ProductName { get; set; } = null!;
        /// <summary>Banderas y nombres de límites del producto, para mostrar el plan sin consultar el catálogo.</summary>
        public bool HasCoreLimits { get; set; }
        public string CompaniesLabel { get; set; } = null!;
        public string UsersLabel { get; set; } = null!;
        public string BranchesLabel { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal MonthlyPrice { get; set; }
        public decimal? YearlyPrice { get; set; }
        public string Currency { get; set; } = null!;
        public int TrialDays { get; set; }
        public int SortOrder { get; set; }
        public int? MaxCompanies { get; set; }
        public int? MaxUsers { get; set; }
        public int? MaxBranches { get; set; }
        public bool IncludesAi { get; set; }
        public string? ApiPlanSlug { get; set; }
        public int? MaxIssuers { get; set; }
        public int? MaxDocumentsPerMonth { get; set; }
        public bool IsActive { get; set; }
    }
}
