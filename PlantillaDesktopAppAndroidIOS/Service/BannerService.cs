using PlantillaDesktopAppAndroidIOS.Data;
using SQLite;
using System.Net.Http.Json;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Service
{
    public class BannerService
    {
        // Conexión a la base de datos SQLite
        private SQLiteAsyncConnection _database; 
        // paso crítico: guardamos la ruta de la BD
        private readonly string _dbPath;
        // Cliente HTTP para llamadas a la API
        private readonly HttpClient _httpClient;
        // Caché en memoria para los banners
        private static List<BannerModel> _cacheBanners;
        // Repositorio para obtener imágenes desde la API
        readonly PressRepository service = new PressRepository();

        // Constructor que recibe la ruta de la base de datos
        public BannerService(string dbPath)
        {
            // Inicializamos la conexión a la base de datos SQLite
            _database = new SQLiteAsyncConnection(dbPath);
            // Referencia al cliente HTTP
            _httpClient = new HttpClient();
            // Aseguramos que la tabla de banners exista
            _database.CreateTableAsync<BannerModel>().Wait();
            // Guardamos la ruta de la base de datos
            _dbPath = dbPath;
        }

        /// <summary>
        /// Este es el método que buscabas: coordina la descarga y el guardado local.
        /// </summary>
        public async Task SincronizarBannersDesdeApiAsync()
        {
            try
            {

                // aseguraramos que la BD esté lista
                await Init();
                // 1. Obtenemos el tipo de la lista al modelo que devuelve tu API
                var bannersApi = service.getImages("Banner");

                // 2. Guardamos en SQLite
                if (bannersApi != null)
                {
                    // Usar RunInTransactionAsync acelera la escritura en disco hasta 10 veces
                    await _database.RunInTransactionAsync(tran =>
                    {
                        // Limpiamos la tabla antes de insertar los nuevos datos
                        foreach (var item in bannersApi)
                        {
                            // Crear el modelo local
                            var local = new BannerModel
                            {
                                // Mapear las propiedades según tu modelo
                                Id = item.ImgID,
                                DatosImagen = item.Imagen
                            };
                            // Insertar o actualizar el registro
                            tran.InsertOrReplace(local);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                // Manejo básico de errores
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
                    //retornamos el caché
                    return _cacheBanners;
                }

                // 2. Aseguramos que la conexión a la BD esté lista
                await Init();

                // 3. Leemos de la base de datos de forma asíncrona
                // .ToListAsync() es pesado si hay muchas imágenes, por eso usamos Task.Run en la UI
                var resultado = await _database.Table<BannerModel>().ToListAsync();

                // 4. Guardamos en el caché para la próxima vez
                _cacheBanners = resultado;

                // 5. Devolvemos el resultado
                return resultado;
            }
            catch (Exception ex)
            {
                //  Manejo básico de errores
                System.Diagnostics.Debug.WriteLine($"Error en GetBannersLocales: {ex.Message}");
                // Devolvemos una lista vacía en caso de error
                return new List<BannerModel>();
            }
        }

        // IMPORTANTE: Agrega este método para que cuando la API descargue fotos nuevas, 
        // el caché se limpie y la app lea los datos actualizados.
        public static void LimpiarCache()
        {
            // Limpiamos el caché
            _cacheBanners = null;
        }


        // Propiedad segura para acceder a la base de datos
        private async Task Init()
        {
            // Si ya está inicializada, no hacemos nada
            if (_database != null) return;
            // Crear la conexión
            _database = new SQLiteAsyncConnection(_dbPath);
            // Asegurar que la tabla exista
            await _database.CreateTableAsync<BannerModel>();
        }

    }
}