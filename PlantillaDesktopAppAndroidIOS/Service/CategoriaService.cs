using PlantillaDesktopAppAndroidIOS.Data;
using SQLite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Service
{
    public class CategoriaService
    {
        // Servicio de acceso a la API
        private readonly PressRepository servicio = new PressRepository();

        // Conexión a la base de datos SQLite
        private readonly SQLiteAsyncConnection _database;
        private readonly HttpClient _httpClient;

        public CategoriaService(string dbPath)
        {
            // Inicializamos la conexión a la base de datos SQLite
            _database = new SQLiteAsyncConnection(dbPath);
            _httpClient = new HttpClient();
        }

        // Inicialización de tablas
        public async Task InicializarAsync()
        {
            try
            {
                // Solo para limpiar duplicados viejos
               // await _database.DropTableAsync<Cat_Imagenes>();
                // Solo para limpiar duplicados viejos
               // await _database.DropTableAsync<Cat_Categorias>();

                // Crear tablas si no existen
                await _database.CreateTableAsync<Cat_Categorias>();
                await _database.CreateTableAsync<Cat_Imagenes>();
            }
            catch (Exception e) {
                e = e;
            }

        }

        // --- MÉTODOS DE LA API (LECTURA) ---

        public async Task<List<Cat_Categorias>> GetCategoriasDesdeApiAsync()
        {
            try
            {
                // Ajusta esta URL a tu endpoint de categorías
                var categfo = servicio.ListarCategoria();

                // Retornamos la lista de categorías
                return categfo;
            }
            catch { return null; }
        }
        // --- MÉTODOS DE LA API (LECTURA) ---
        public async Task<List<Cat_Imagenes>> GetImagenesDesdeApiAsync()
        {
            try
            {
                // Tu endpoint actual que devuelve byte[]
                var iamges= servicio.getImages("Catalogo");

                return iamges;
            }
            catch { return null; }
        }

        // --- LÓGICA DE SINCRONIZACIÓN (Para LoadingPage) ---

        public async Task SincronizarTodoAsync()
        {
            // 1. Sincronizar Categorías (Encabezados)
            var catsApi = await GetCategoriasDesdeApiAsync();
            if (catsApi != null)
            {
                foreach (var cat in catsApi)
                    await _database.InsertOrReplaceAsync(cat);
            }

            // 2. Sincronizar Imágenes (Catálogo) con CheckSum
            var imgsApi = await GetImagenesDesdeApiAsync();
            if (imgsApi != null)
            {
                foreach (var imgApi in imgsApi)
                {
                    // Calculamos el Hash localmente porque la API es de solo lectura
                    string hashNuevo = CalcularHash(imgApi.Imagen);
                    // Buscamos si ya existe en la BD local
                    var local = await _database.Table<Cat_Imagenes>()
                                               .Where(x => x.ImgID == imgApi.ImgID)
                                               .FirstOrDefaultAsync();
                    // Si no existe, o si el CheckSum es diferente, actualizamos
                    if (local == null)
                    {
                        // Nueva imagen
                        imgApi.CheckSum = hashNuevo;
                        // Insertamos la nueva imagen
                        await _database.InsertAsync(imgApi);
                    }
                    else if (local.CheckSum != hashNuevo)
                    {
                        // Imagen actualizada
                        imgApi.CheckSum = hashNuevo;
                        // Actualizamos la imagen existente
                        await _database.UpdateAsync(imgApi);
                    }
                }
            }
        }

        // --- LÓGICA DE CARGA LOCAL (Para MenuPrincipal) ---

        public async Task<List<GrupoCategoria>> GetMenuEstructuradoAsync()
        {
            try
            {
                // Obtenemos categorías e imágenes de la BD local (sin internet)
                var categorias = await _database.Table<Cat_Categorias>().ToListAsync();
                var todasLasImgs = await _database.Table<Cat_Imagenes>().ToListAsync();

                // Agrupamos las imágenes según su destino para armar los renglones
                return categorias.Select(c => new GrupoCategoria
                {
                    // Asignamos el nombre de la sección
                    NombreSeccion = c.NombreCategoria,
                    // Filtramos las imágenes que pertenecen a esta categoría
                    Imagenes = todasLasImgs.Where(i => i.TitutoImagen == c.NombreCategoria).ToList()

                }).ToList();
            }catch(Exception e)
            {
                return null;
            }
          
        }

        // --- UTILIDADES ---

        private string CalcularHash(byte[] datos)
        {
            // Usamos SHA256 para calcular el hash de los datos
            if (datos == null || datos.Length == 0) return string.Empty;
            // Crear instancia de SHA256
            using var sha256 = SHA256.Create();
            // Calcular el hash y convertirlo a una cadena hexadecimal
            return BitConverter.ToString(sha256.ComputeHash(datos)).Replace("-", "");
        }
    }

    // --- MODELOS DE APOYO ---


    // Modelo combinado de Categoría e Imágenes para el menú
    public class CategoriaModel
    {
        [PrimaryKey]
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}
