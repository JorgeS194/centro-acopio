using System.Text.RegularExpressions;
using CentroAcopioApi.Constantes;
using CentroAcopioApi.Exceptions;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Validaciones de negocio compartidas por Donaciones y Entregas.
    /// Todas lanzan SolicitudInvalidaException (la API responde 400).
    /// </summary>
    public static class Validaciones
    {
        // No se permite repetir un mismo signo seguido (por ejemplo ".." o "((").
        private static readonly Regex _signoRepetido =
            new(@"([.,()])\1", RegexOptions.CultureInvariant);

        /// <summary>
        /// Valida la descripción de una donación y devuelve el texto limpio
        /// (sin espacios de más). Reglas: obligatoria, 3 a 250 caracteres,
        /// mínimo 3 letras, paréntesis balanceados y sin signos repetidos seguidos.
        /// </summary>
        public static string ValidarDescripcion(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                throw new SolicitudInvalidaException("La descripción es obligatoria.");
            }

            // Un solo espacio entre palabras y sin espacios en los extremos.
            string limpia = Regex.Replace(descripcion.Trim(), @"\s+", " ");

            if (limpia.Length < 3 || limpia.Length > 250)
            {
                throw new SolicitudInvalidaException(
                    "La descripción debe tener entre 3 y 250 caracteres.");
            }

            if (_signoRepetido.IsMatch(limpia))
            {
                throw new SolicitudInvalidaException(
                    "La descripción no puede repetir un mismo signo seguido (por ejemplo .. o (().");
            }

            if (!ParentesisBalanceados(limpia))
            {
                throw new SolicitudInvalidaException(
                    "Los paréntesis de la descripción deben abrirse y cerrarse correctamente.");
            }

            if (ContarLetras(limpia) < 3)
            {
                throw new SolicitudInvalidaException(
                    "La descripción debe tener al menos 3 letras.");
            }

            return limpia;
        }

        /// <summary>
        /// Si el producto es de tipo Ropa, talla, grupo de edad y sexo son obligatorios
        /// y deben pertenecer al catálogo. Si no es Ropa, los tres deben venir en null.
        /// </summary>
        public static void ValidarCamposRopa(string tipoProducto, string? talla, string? grupoEdad, string? sexo)
        {
            if (tipoProducto == Catalogo.ROPA)
            {
                ValidarOpcion(talla, Catalogo.TALLAS,
                    "Seleccione la talla de la prenda.");
                ValidarOpcion(grupoEdad, Catalogo.GRUPOS_EDAD,
                    "Seleccione si la prenda es para niño o adulto.");
                ValidarOpcion(sexo, Catalogo.SEXOS,
                    "Seleccione si la prenda es para hombre, mujer o unisex.");
                return;
            }

            if (talla is not null || grupoEdad is not null || sexo is not null)
            {
                throw new SolicitudInvalidaException(
                    "La talla, el grupo de edad y el sexo solo aplican a productos de tipo Ropa.");
            }
        }

        // Verifica que se haya indicado un valor y que esté en la lista permitida.
        private static void ValidarOpcion(string? valor, string[] opciones, string mensajeFalta)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new SolicitudInvalidaException(mensajeFalta);
            }

            if (!opciones.Contains(valor))
            {
                throw new SolicitudInvalidaException("El valor seleccionado no es válido.");
            }
        }

        // Cada ")" debe cerrar un "(" abierto antes y al final no puede quedar ninguno abierto.
        private static bool ParentesisBalanceados(string texto)
        {
            int abiertos = 0;

            foreach (char c in texto)
            {
                if (c == '(')
                {
                    abiertos++;
                }
                else if (c == ')')
                {
                    abiertos--;

                    if (abiertos < 0)
                    {
                        return false;
                    }
                }
            }

            return abiertos == 0;
        }

        private static int ContarLetras(string texto)
        {
            int total = 0;

            foreach (char c in texto)
            {
                if (char.IsLetter(c))
                {
                    total++;
                }
            }

            return total;
        }
    }
}