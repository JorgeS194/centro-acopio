namespace CentroAcopio.WinForms
{
    /// <summary>
    /// Valores fijos del sistema: tipos de donación y opciones de la ropa.
    /// Deben coincidir con los valores permitidos por la API.
    /// </summary>
    public static class Catalogo
    {
        public const string ALIMENTOS = "Alimentos";
        public const string ROPA = "Ropa";
        public const string INSUMOS = "Insumos";

        // Opción de los filtros de reporte que significa "sin filtrar".
        public const string TODOS = "Todos";

        // Primera opción de la lista de donantes: la donación no tiene donante (donanteId = null).
        public const string ANONIMO = "Anónimo";

        public static readonly string[] TIPOS = { ALIMENTOS, ROPA, INSUMOS };
        public static readonly string[] TALLAS = { "XS", "S", "M", "L", "XL", "XXL" };
        public static readonly string[] GRUPOS_EDAD = { "Niño", "Adulto" };
        public static readonly string[] SEXOS = { "Hombre", "Mujer", "Unisex" };
    }
}
