using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly ISqlSugarClient _db;

        public ContactRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<Contact> GetByIdAsync(int id)
        {
            return await _db.Queryable<Contact>()
                .Where(c => c.ID == id && c.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<Contact>> GetByCustomerIdAsync(int customerId)
        {
            return await _db.Queryable<Contact>()
                .Where(c => c.CustomerId == customerId && c.IsDelete == false)
                .OrderBy(c => c.CreateTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Contact>> GetAllAsync()
        {
            return await _db.Queryable<Contact>()
                .Where(c => c.IsDelete == false)
                .OrderBy(c => c.CreateTime)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Contact contact)
        {
            return await _db.Insertable(contact).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(Contact contact)
        {
            await _db.Updateable(contact).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<Contact>()
                .SetColumns(c => c.IsDelete == true)
                .Where(c => c.ID == id)
                .ExecuteCommandAsync();
        }
    }
}