using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer> GetByIdAsync(int id);
        Task<Customer> GetByCustomerNoAsync(string customerNo);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<IEnumerable<Customer>> GetByResponsiblePersonAsync(string responsiblePerson);
        Task<IEnumerable<Customer>> SearchAsync(string keyword);
        Task<int> AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(int id);
        Task<bool> ExistsByCustomerNameAsync(string customerName);
        Task<bool> ExistsByCustomerNoAsync(string customerNo);
    }
}