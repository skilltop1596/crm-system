using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface ICustomerService
    {
        Task<CustomerResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<CustomerResponseDTO?>> GetAllAsync();
        Task<IEnumerable<CustomerResponseDTO?>> SearchAsync(string keyword);
        Task<int> CreateAsync(CustomerCreateDTO dto, string creater);
        Task UpdateAsync(CustomerUpdateDTO dto, string modifier);
        Task DeleteAsync(int id);
    }

    public class CustomerService(ICustomerRepository customerRepository) : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository = customerRepository;

        public async Task<CustomerResponseDTO?> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            return customer is null ? null : MapToResponseDTO(customer);
        }

        public async Task<IEnumerable<CustomerResponseDTO?>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return customers.Select(c => c is null ? null : MapToResponseDTO(c));
        }

        public async Task<IEnumerable<CustomerResponseDTO?>> SearchAsync(string keyword)
        {
            var customers = await _customerRepository.SearchAsync(keyword);
            return customers.Select(c => c is null ? null : MapToResponseDTO(c));
        }

        public async Task<int> CreateAsync(CustomerCreateDTO dto, string creater)
        {
            var customer = new Customer
            {
                CustomerNo = GenerateCustomerNo(),
                CustomerName = dto.CustomerName ?? string.Empty,
                Industry = dto.Industry ?? string.Empty,
                CustomerLevel = dto.CustomerLevel ?? string.Empty,
                Source = dto.Source ?? string.Empty,
                ContactPhone = dto.ContactPhone ?? string.Empty,
                Address = dto.Address ?? string.Empty,
                ProductionScale = dto.ProductionScale ?? string.Empty,
                MainProduct = dto.MainProduct ?? string.Empty,
                BudgetRange = dto.BudgetRange ?? string.Empty,
                DecisionCycle = dto.DecisionCycle ?? string.Empty,
                ResponsiblePerson = dto.ResponsiblePerson ?? string.Empty,
                Status = "Active",
                Creater = creater ?? string.Empty,
                CreateTime = DateTime.Now,
                IsDelete = false
            };

            return await _customerRepository.AddAsync(customer);
        }

        public async Task UpdateAsync(CustomerUpdateDTO dto, string modifier)
        {
            var customer = await _customerRepository.GetByIdAsync(dto.ID);
            if (customer is null)
                throw new Exception("客户不存在");

            customer.CustomerName = dto.CustomerName ?? customer.CustomerName;
            customer.Industry = dto.Industry ?? customer.Industry;
            customer.CustomerLevel = dto.CustomerLevel ?? customer.CustomerLevel;
            customer.Source = dto.Source ?? customer.Source;
            customer.ContactPhone = dto.ContactPhone ?? customer.ContactPhone;
            customer.Address = dto.Address ?? customer.Address;
            customer.ProductionScale = dto.ProductionScale ?? customer.ProductionScale;
            customer.MainProduct = dto.MainProduct ?? customer.MainProduct;
            customer.BudgetRange = dto.BudgetRange ?? customer.BudgetRange;
            customer.DecisionCycle = dto.DecisionCycle ?? customer.DecisionCycle;
            customer.ResponsiblePerson = dto.ResponsiblePerson ?? customer.ResponsiblePerson;
            customer.Modifier = modifier ?? customer.Modifier;
            customer.ModifyTime = DateTime.Now;

            await _customerRepository.UpdateAsync(customer);
        }

        public async Task DeleteAsync(int id) => await _customerRepository.DeleteAsync(id);

        private static string GenerateCustomerNo()
        {
            return $"CUST{DateTime.Now:yyyyMMdd}{DateTime.Now.Ticks.ToString().Substring(8)}";
        }

        private static CustomerResponseDTO MapToResponseDTO(Customer customer)
        {
            return new CustomerResponseDTO
            {
                ID = customer.ID,
                CustomerNo = customer.CustomerNo,
                CustomerName = customer.CustomerName,
                Industry = customer.Industry,
                CustomerLevel = customer.CustomerLevel,
                Source = customer.Source,
                ContactPhone = customer.ContactPhone,
                Address = customer.Address,
                ProductionScale = customer.ProductionScale,
                MainProduct = customer.MainProduct,
                BudgetRange = customer.BudgetRange,
                DecisionCycle = customer.DecisionCycle,
                ResponsiblePerson = customer.ResponsiblePerson,
                Status = customer.Status,
                Creater = customer.Creater,
                CreateTime = customer.CreateTime,
                Modifier = customer.Modifier,
                ModifyTime = customer.ModifyTime,
                Contacts = [],
                FollowRecords = []
            };
        }
    }
}