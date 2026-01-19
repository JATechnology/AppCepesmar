using SQLite;
using System.Net.Http.Json;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Service
{
    public class NotificationService
    {
        private readonly SQLiteAsyncConnection _database;
        private readonly HttpClient _httpClient;

        // Pasamos la conexión de la DB por el constructor o usamos la de App.Database
        public NotificationService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _httpClient = new HttpClient();

            // Aseguramos que la tabla exista
            _database.CreateTableAsync<NotificacionModel>().Wait();
        }

        // --- MÉTODOS DE BASE DE DATOS LOCAL ---

        public async Task<List<NotificacionModel>> GetNotificacionesLocalesAsync()
        {
            // Retorna las notificaciones ordenadas por fecha (más reciente primero)
            return await _database.Table<NotificacionModel>()
                                  .OrderByDescending(x => x.Fecha)
                                  .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync()
        {
            // Cuenta las notificaciones donde Leido es false
            return await _database.Table<NotificacionModel>()
                                  .Where(x => !x.Leido)
                                  .CountAsync();
        }

        public async Task MarkAllAsReadAsync()
        {
            var unread = await _database.Table<NotificacionModel>()
                                        .Where(x => !x.Leido)
                                        .ToListAsync();

            foreach (var notif in unread)
            {
                notif.Leido = true;
                await _database.UpdateAsync(notif);
            }
        }

        // --- MÉTODOS DE API ---

        public async Task SincronizarNotificacionesDeApiAsync()
        {
            try
            {
                // Reemplaza con tu URL real
                var notificacionesApi = await _httpClient.GetFromJsonAsync<List<NotificacionModel>>("https://tuapi.com/notificaciones");

                if (notificacionesApi != null)
                {
                    foreach (var notif in notificacionesApi)
                    {
                        // InsertOrReplace usa el ID de la API para no duplicar en SQLite
                        await _database.InsertOrReplaceAsync(notif);
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejar errores de conexión aquí
                Console.WriteLine($"Error de Sincronización: {ex.Message}");
            }
        }

        public async Task BorrarTodoAsync()
        {
            await _database.DeleteAllAsync<NotificacionModel>();
        }
    }
}