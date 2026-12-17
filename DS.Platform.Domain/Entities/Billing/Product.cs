using System.Collections.Generic;
using DS.Platform.Domain.Contracts;
using DS.Platform.Domain.Enums;

namespace DS.Platform.Domain.Entities.Billing
{
    /// <summary>
    /// Producto o plataforma que se vende con planes (ERP, Académico, Transporte, API SUNAT…). Es la categoría de los planes y de las
    /// suscripciones. Las banderas dicen qué lleva un plan de este producto, así una plataforma nueva se da de alta desde la consola
    /// sin tocar código: límites base (empresas, usuarios, sucursales, con el nombre que cada producto les da), IA, API SUNAT y si
    /// administra instancias con licencia.
    /// </summary>
    public class Product : AuditableEntity<int>, IConcurrencyChecked
    {
        /// <summary>Identificador corto único (minúsculas, números y guion): erp, academic, transport, api-sunat.</summary>
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        /// <summary>Clase del icono feather del producto (icon-briefcase, icon-truck…).</summary>
        public string Icon { get; set; } = "icon-box";
        /// <summary>Orden de las categorías en los listados y pestañas.</summary>
        public int SortOrder { get; set; }

        /// <summary>Sus planes llevan límites de empresas, usuarios y sucursales.</summary>
        public bool HasCoreLimits { get; set; } = true;
        /// <summary>Nombre del límite de empresas en este producto (Empresas, Instituciones…).</summary>
        public string CompaniesLabel { get; set; } = "Empresas";
        public string UsersLabel { get; set; } = "Usuarios";
        /// <summary>Nombre del límite de sucursales en este producto (Sucursales, Sedes, Agencias…).</summary>
        public string BranchesLabel { get; set; } = "Sucursales";
        /// <summary>Sus planes pueden incluir IA.</summary>
        public bool AllowsAi { get; set; }
        public ProductApiMode ApiMode { get; set; } = ProductApiMode.None;
        /// <summary>Sus suscripciones se enlazan con instancias del ERP: licencia, despliegue y credenciales de la API (solo el ERP hoy).</summary>
        public bool ManagesInstances { get; set; }

        public virtual ICollection<Plan> Plans { get; set; } = new List<Plan>();
    }
}
