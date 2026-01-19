using PlantillaDesktopAppAndroidIOS.Data;
using SQLite;
using System.Net.Http.Json;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Service
{
    public class BannerService
    {
        private SQLiteAsyncConnection _database; 
        private readonly string _dbPath;
        private readonly HttpClient _httpClient;
        private static List<BannerModel> _cacheBanners;

        readonly PressRepository service = new PressRepository();

        public BannerService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _httpClient = new HttpClient();
            // Aseguramos que la tabla de banners exista
            _database.CreateTableAsync<BannerModel>().Wait();
            _dbPath = dbPath;
        }

        /// <summary>
        /// Este es el método que buscabas: coordina la descarga y el guardado local.
        /// </summary>
        public async Task SincronizarBannersDesdeApiAsync()
        {
            try
            {

                // PASO CRÍTICO: Asegurar que la BD esté lista
                await Init();
                // 1. Cambiamos el tipo de la lista al modelo que devuelve tu API
                // Nota: Asegúrate de que los nombres coincidan con el JSON de la API
                var bannersApi = service.getImages("Banner");

                if (bannersApi != null)
                {
                    // Usar RunInTransactionAsync acelera la escritura en disco hasta 10 veces
                    await _database.RunInTransactionAsync(tran =>
                    {
                        foreach (var item in bannersApi)
                        {
                            var local = new BannerModel
                            {
                                Id = item.ImgID,
                                DatosImagen = item.Imagen
                            };
                            tran.InsertOrReplace(local);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de sincronización: {ex.Message}");
            }
        }

        // Método para obtener los banners desde SQLite para la UI
        public async Task<List<BannerModel>> GetBannersLocalesAsync()
        {
            try
            {
                // 1. Si ya los tenemos en memoria, los devolvemos de inmediato
                if (_cacheBanners != null && _cacheBanners.Any())
                {
                    return _cacheBanners;
                }

                // 2. Aseguramos que la conexión a la BD esté lista
                await Init();

                // 3. Leemos de la base de datos de forma asíncrona
                // .ToListAsync() es pesado si hay muchas imágenes, por eso usamos Task.Run en la UI
                var resultado = await _database.Table<BannerModel>().ToListAsync();

                // 4. Guardamos en el caché para la próxima vez
                _cacheBanners = resultado;

                return resultado;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en GetBannersLocales: {ex.Message}");
                return new List<BannerModel>();
            }
        }

        // IMPORTANTE: Agrega este método para que cuando la API descargue fotos nuevas, 
        // el caché se limpie y la app lea los datos actualizados.
        public static void LimpiarCache()
        {
            _cacheBanners = null;
        }


        // Propiedad segura para acceder a la base de datos
        private async Task Init()
        {
            if (_database != null) return;

            _database = new SQLiteAsyncConnection(_dbPath);
            await _database.CreateTableAsync<BannerModel>();
        }

    }
}