using DS.Platform.Domain.Entities.Billing;
using DS.Platform.Domain.Enums;

namespace DS.Platform.Tests.Support
{
    /// <summary>
    /// Los cuatro productos con que la migración siembra el catálogo (mismos Id y banderas). <see cref="TestDatabase"/> los siembra en
    /// cada base en memoria; <see cref="Entity"/> arma el objeto para pruebas sin base de datos.
    /// </summary>
    public static class KnownProducts
    {
        public const int Erp = 1;
        public const int ApiSunat = 2;
        public const int Academic = 3;
        public const int Transport = 4;

        public static Product Entity(int id) => id switch
        {
            Erp => New(Erp, "erp", "ERP", 1, true, "Empresas", "Usuarios", "Sucursales", true, ProductApiMode.Included, true),
            Academic => New(Academic, "academic", "Académico", 2, true, "Instituciones", "Usuarios", "Sedes", false, ProductApiMode.Included, false),
            Transport => New(Transport, "transport", "Transporte", 3, true, "Empresas", "Usuarios", "Agencias", false, ProductApiMode.Included, false),
            _ => New(ApiSunat, "api-sunat", "API SUNAT", 4, false, "Empresas", "Usuarios", "Sucursales", false, ProductApiMode.Own, false)
        };

        public static IEnumerable<Product> All() => new[] { Erp, Academic, Transport, ApiSunat }.Select(Entity);

        private static Product New(int id, string code, string name, int order, bool core, string companies, string users, string branches,
            bool ai, ProductApiMode api, bool instances) => new()
        {
            Id = id, Code = code, Name = name, Icon = "icon-box", SortOrder = order, HasCoreLimits = core, CompaniesLabel = companies,
            UsersLabel = users, BranchesLabel = branches, AllowsAi = ai, ApiMode = api, ManagesInstances = instances,
            IsActive = true, CreatedBy = "System", CreatedOn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
    }
}
