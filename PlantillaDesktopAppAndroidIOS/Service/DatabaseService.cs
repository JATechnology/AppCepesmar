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
            _database = new SQLiteAsyncConnection(dbPath);
            // Creamos la tabla de Banners automáticamente
            _database.CreateTableAsync<BannerModel>().Wait();
            // Aprovecha para crear la de notificaciones y categorías
            _database.CreateTableAsync<NotificacionModel>().Wait();
            _database.CreateTableAsync<CategoriaModel>().Wait();
        }

        // Métodos para Banners
        public Task<List<BannerModel>> GetBannersAsync()
        {
            return _database.Table<BannerModel>().ToListAsync();
        }

        public Task<int> SaveBannerAsync(BannerModel banner)
        {
            // Si el ID ya existe lo actualiza, si no lo inserta
            return _database.InsertOrReplaceAsync(banner);
        }

        public Task<int> DeleteAllBannersAsync()
        {
            return _database.DeleteAllAsync<BannerModel>();
        }
    }
}

