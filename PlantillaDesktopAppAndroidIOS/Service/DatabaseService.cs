using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Service
{
    public class DatabaseService
    {

        private SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            // Inicializamos la conexión a la base de datos SQLite
            _database = new SQLiteAsyncConnection(dbPath);
            // Creamos la tabla de Banners automáticamente
            _database.CreateTableAsync<BannerModel>().Wait();
            // Aprovecha para crear la de notificaciones y categorías
            _database.CreateTableAsync<NotificacionModel>().Wait();
            // Y la de categorías
            _database.CreateTableAsync<CategoriaModel>().Wait();
        }

        // Métodos para Banners
        public Task<List<BannerModel>> GetBannersAsync()
        {
            // Devuelve todos los banners almacenados en la base de datos
            return _database.Table<BannerModel>().ToListAsync();
        }
        // Guarda o actualiza un banner
        public Task<int> SaveBannerAsync(BannerModel banner)
        {
            // Si el ID ya existe lo actualiza, si no lo inserta
            return _database.InsertOrReplaceAsync(banner);
        }
        // Elimina todos los banners
        public Task<int> DeleteAllBannersAsync()
        {
            // Borra todos los registros de la tabla de banners
            return _database.DeleteAllAsync<BannerModel>();
        }
    }
}

