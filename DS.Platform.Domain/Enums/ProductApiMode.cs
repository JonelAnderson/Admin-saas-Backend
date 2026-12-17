namespace DS.Platform.Domain.Enums
{
    /// <summary>Cómo se relaciona un producto con la API SUNAT.</summary>
    public enum ProductApiMode
    {
        /// <summary>Sin API SUNAT: sus planes no llevan plan de la API ni límites de emisión.</summary>
        None = 0,

        /// <summary>La API SUNAT puede ir incluida en el plan (ERP, Académico, Transporte): opcional, con su plan y sus límites de emisión.</summary>
        Included = 1,

        /// <summary>El producto es la propia API SUNAT: cada plan indica el plan de la API que se aplica y sus límites de emisión.</summary>
        Own = 2
    }
}
