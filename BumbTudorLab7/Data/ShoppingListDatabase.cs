using BumbTudorLab7.Models;
using SQLite;

namespace BumbTudorLab7.Data
{
    public class ShoppingListDatabase
    {
        SQLiteAsyncConnection? database;

        async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (database is not null)
                return database;
            database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            // Aici sqlite-net va adăuga automat coloana nouă (Budget) în tabel
            await database.CreateTableAsync<ShopList>();
            return database;
        }

        public async Task<List<ShopList>> GetShopListsAsync()
        {
            var db = await GetConnectionAsync();
            return await db.Table<ShopList>()
                .OrderByDescending(s => s.Date)
                .ToListAsync();
        }

        // Sarcina 1: Metoda de căutare
        public async Task<List<ShopList>> SearchShopListsAsync(string text)
        {
            var db = await GetConnectionAsync();

            // Dacă textul este gol, returnăm toate listele
            if (string.IsNullOrWhiteSpace(text))
            {
                return await db.Table<ShopList>()
                    .OrderByDescending(s => s.Date)
                    .ToListAsync();
            }

            // Altfel, filtrăm după descriere și ordonăm descrescător după dată
            return await db.Table<ShopList>()
                .Where(s => s.Description.Contains(text))
                .OrderByDescending(s => s.Date)
                .ToListAsync();
        }

        public async Task<ShopList?> GetShopListAsync(int id)
        {
            var db = await GetConnectionAsync();
            return await db.Table<ShopList>()
                .Where(s => s.ID == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveShopListAsync(ShopList slist)
        {
            var db = await GetConnectionAsync();
            return slist.ID != 0
                ? await db.UpdateAsync(slist)
                : await db.InsertAsync(slist);
        }

        public async Task<int> DeleteShopListAsync(ShopList slist)
        {
            var db = await GetConnectionAsync();
            return await db.DeleteAsync(slist);
        }
    }
}