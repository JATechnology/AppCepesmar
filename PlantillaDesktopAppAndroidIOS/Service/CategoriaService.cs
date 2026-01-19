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
        private readonly PressRepository servicio = new PressRepository();


        private readonly SQLiteAsyncConnection _database;
        private readonly HttpClient _httpClient;

        public CategoriaService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _httpClient = new HttpClient();
        }

        // Inicialización de tablas
        public async Task InicializarAsync()
        {
            try
            {
                // Solo para limpiar duplicados viejos
                await _database.DropTableAsync<Cat_Imagenes>();
                // Solo para limpiar duplicados viejos
                await _database.DropTableAsync<Cat_Categorias>();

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
                return categfo;
            }
            catch { return null; }
        }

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

                    var local = await _database.Table<Cat_Imagenes>()
                                               .Where(x => x.ImgID == imgApi.ImgID)
                                               .FirstOrDefaultAsync();

                    if (local == null)
                    {
                        imgApi.CheckSum = hashNuevo;
                        await _database.InsertAsync(imgApi);
                    }
                    else if (local.CheckSum != hashNuevo)
                    {
                        imgApi.CheckSum = hashNuevo;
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
                    NombreSeccion = c.NombreCategoria,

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
            if (datos == null || datos.Length == 0) return string.Empty;
            using var sha256 = SHA256.Create();
            return BitConverter.ToString(sha256.ComputeHash(datos)).Replace("-", "");
        }
    }

    // --- MODELOS DE APOYO ---

 

    public class CategoriaModel
    {
        [PrimaryKey]
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}
