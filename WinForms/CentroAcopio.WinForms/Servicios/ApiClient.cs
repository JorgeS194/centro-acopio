using System.Net.Http.Json;
using System.Text.Json;

namespace CentroAcopio.WinForms.Servicios
{
    /// <summary>
    /// Única clase que usa HttpClient. Los formularios solo llaman a sus métodos
    /// y cualquier fallo se convierte en una <see cref="ApiException"/>.
    /// </summary>
    public static class ApiClient
    {
        private const string URL_BASE = "https://localhost:7001/";
        private const int TIMEOUT_SEGUNDOS = 15;

        // Una sola instancia para toda la aplicación.
        private static readonly HttpClient _http = new HttpClient
        {
            BaseAddress = new Uri(URL_BASE),
            Timeout = TimeSpan.FromSeconds(TIMEOUT_SEGUNDOS)
        };

        private static readonly JsonSerializerOptions _json = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        /// <summary>
        /// GET: consulta un recurso o una lista y devuelve el JSON convertido a T.
        /// </summary>
        public static async Task<T?> ObtenerAsync<T>(string ruta)
        {
            HttpResponseMessage respuesta = await EnviarAsync(() => _http.GetAsync(ruta));
            return await LeerAsync<T>(respuesta);
        }

        /// <summary>
        /// POST: crea un recurso y devuelve el objeto creado (la API responde 201).
        /// </summary>
        public static async Task<T?> CrearAsync<T>(string ruta, object cuerpo)
        {
            HttpResponseMessage respuesta = await EnviarAsync(() => _http.PostAsJsonAsync(ruta, cuerpo, _json));
            return await LeerAsync<T>(respuesta);
        }

        /// <summary>
        /// PUT: actualiza un recurso (la API responde 204, sin cuerpo).
        /// </summary>
        public static async Task ActualizarAsync(string ruta, object cuerpo)
        {
            await EnviarAsync(() => _http.PutAsJsonAsync(ruta, cuerpo, _json));
        }

        /// <summary>
        /// DELETE: elimina un recurso (la API responde 204, sin cuerpo).
        /// </summary>
        public static async Task EliminarAsync(string ruta)
        {
            await EnviarAsync(() => _http.DeleteAsync(ruta));
        }

        /// <summary>
        /// Agrega a la ruta los parámetros de filtro que tengan valor (los nulos no se envían: significan "sin filtrar").
        /// </summary>
        public static string ConstruirRuta(string ruta, params (string Nombre, string? Valor)[] parametros)
        {
            List<string> pares = new List<string>();

            foreach ((string nombre, string? valor) in parametros)
            {
                if (valor != null)
                {
                    pares.Add(nombre + "=" + Uri.EscapeDataString(valor));
                }
            }

            return pares.Count == 0 ? ruta : ruta + "?" + string.Join("&", pares);
        }

        // Envía la petición y convierte cualquier fallo (red, tiempo agotado o código de error) en ApiException.
        private static async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> envio)
        {
            HttpResponseMessage respuesta;

            try
            {
                respuesta = await envio();
            }
            catch (HttpRequestException)
            {
                throw new ApiException("No se pudo conectar con la API. Verifique que esté en ejecución.", 0);
            }
            catch (TaskCanceledException)
            {
                throw new ApiException("La API tardó demasiado en responder.", 0);
            }

            if (!respuesta.IsSuccessStatusCode)
            {
                string cuerpo = await respuesta.Content.ReadAsStringAsync();
                int estado = (int)respuesta.StatusCode;

                throw new ApiException(ExtraerMensaje(cuerpo, estado), estado);
            }

            return respuesta;
        }

        private static async Task<T?> LeerAsync<T>(HttpResponseMessage respuesta)
        {
            try
            {
                return await respuesta.Content.ReadFromJsonAsync<T>(_json);
            }
            catch (JsonException)
            {
                throw new ApiException("La API devolvió una respuesta que no se pudo leer.", 0);
            }
        }

        // Lee "errors" (validación automática) o "detail" (error de negocio).
        private static string ExtraerMensaje(string cuerpo, int estado)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(cuerpo);
                JsonElement raiz = doc.RootElement;

                if (raiz.TryGetProperty("errors", out JsonElement errores))
                {
                    return string.Join("\n", errores.EnumerateObject()
                        .SelectMany(p => p.Value.EnumerateArray().Select(m => m.GetString())));
                }

                if (raiz.TryGetProperty("detail", out JsonElement detalle) && detalle.GetString() is string texto)
                {
                    return texto;
                }
            }
            catch (JsonException)
            {
                // El cuerpo no era JSON: se usa el mensaje general de abajo.
            }
            catch (InvalidOperationException)
            {
                // El JSON no tenía la forma esperada: se usa el mensaje general de abajo.
            }

            return estado == 404 ? "El registro no existe." : "Error inesperado del servidor (código " + estado + ").";
        }
    }
}
