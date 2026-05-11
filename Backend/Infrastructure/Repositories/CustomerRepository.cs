using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ISqlSugarClient _db;

        public CustomerRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<Customer> GetByIdAsync(int id)
        {
            return await _db.Queryable<Customer>()
                .Where(c => c.ID == id && c.IsDelete == false)
                .FirstAsync();
        }

        public async Task<Customer> GetByCustomerNoAsync(string customerNo)
        {
            return await _db.Queryable<Customer>()
                .Where(c => c.CustomerNo == customerNo && c.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _db.Queryable<Customer>()
                .Where(c => c.IsDelete == false)
                .OrderBy(c => c.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Customer>> GetByResponsiblePersonAsync(string responsiblePerson)
        {
            return await _db.Queryable<Customer>()
                .Where(c => c.ResponsiblePerson == responsiblePerson && c.IsDelete == false)
                .OrderBy(c => c.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Customer>> SearchAsync(string keyword)
        {
            return await _db.Queryable<Customer>()
                .Where(c => c.IsDelete == false && 
                    (c.CustomerName.Contains(keyword) || 
                     c.CustomerNo.Contains(keyword) || 
                     c.ContactPhone.Contains(keyword)))
                .OrderBy(c => c.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Customer customer)
        {
            return await _db.Insertable(customer).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            await _db.Updateable(customer).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<Customer>()
                .SetColumns(c => c.IsDelete == true)
                .Where(c => c.ID == id)
                .ExecuteCommandAsync();
        }

        public async Task<bool> ExistsByCustomerNameAsync(string customerName)
        {
            return await _db.Queryable<Customer>()
                .AnyAsync(c => c.CustomerName == customerName && c.IsDelete == false);
        }

        public async Task<bool> ExistsByCustomerNoAsync(string customerNo)
        {
            return await _db.Queryable<Customer>()
                .AnyAsync(c => c.CustomerNo == customerNo && c.IsDelete == false);
        }
    }
}