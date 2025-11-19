using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SQLite;
using Microsoft.Maui.Storage;

// 👇 alias para que sea el MISMO tipo en todos lados
using ContactModel = maui_crud_app.Models.DiegoFlores23020026;

namespace maui_crud_app.Services
{
    public class ContactDatabase
    {
        private readonly SQLiteAsyncConnection _db;

        public ContactDatabase()
        {
            var dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "contacts.db3");

            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<ContactModel>().Wait();
        }

        public Task<List<ContactModel>> GetContactsAsync()
        {
            return _db.Table<ContactModel>()
                      .OrderBy(c => c.Name)
                      .ToListAsync();
        }

        public Task<ContactModel?> GetContactAsync(int id)
        {
            return _db.Table<ContactModel>()
                      .Where(c => c.Id == id)
                      .FirstOrDefaultAsync();
        }

        public Task<int> SaveContactAsync(ContactModel contact)
        {
            if (contact.Id != 0)
                return _db.UpdateAsync(contact);
            else
                return _db.InsertAsync(contact);
        }

        public Task<int> DeleteContactAsync(ContactModel contact)
        {
            return _db.DeleteAsync(contact);
        }
    }
}
