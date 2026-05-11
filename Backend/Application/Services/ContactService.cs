using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IContactService
    {
        Task<ContactResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<ContactResponseDTO?>> GetByCustomerIdAsync(int customerId);
        Task<int> CreateAsync(ContactCreateDTO dto, string creater);
        Task UpdateAsync(ContactUpdateDTO dto, string modifier);
        Task DeleteAsync(int id);
    }

    public class ContactService(IContactRepository contactRepository) : IContactService
    {
        private readonly IContactRepository _contactRepository = contactRepository;

        public async Task<ContactResponseDTO?> GetByIdAsync(int id)
        {
            var contact = await _contactRepository.GetByIdAsync(id);
            return contact is null ? null : MapToResponseDTO(contact);
        }

        public async Task<IEnumerable<ContactResponseDTO?>> GetByCustomerIdAsync(int customerId)
        {
            var contacts = await _contactRepository.GetByCustomerIdAsync(customerId);
            return contacts.Select(c => c is null ? null : MapToResponseDTO(c));
        }

        public async Task<int> CreateAsync(ContactCreateDTO dto, string creater)
        {
            var contact = new Contact
            {
                CustomerId = dto.CustomerId,
                ContactName = dto.ContactName ?? string.Empty,
                Position = dto.Position ?? string.Empty,
                Phone = dto.Phone ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                Remark = dto.Remark ?? string.Empty,
                Creater = creater ?? string.Empty,
                CreateTime = DateTime.Now,
                IsDelete = false
            };

            return await _contactRepository.AddAsync(contact);
        }

        public async Task UpdateAsync(ContactUpdateDTO dto, string modifier)
        {
            var contact = await _contactRepository.GetByIdAsync(dto.ID);
            if (contact is null)
                throw new Exception("联系人不存在");

            contact.ContactName = dto.ContactName ?? contact.ContactName;
            contact.Position = dto.Position ?? contact.Position;
            contact.Phone = dto.Phone ?? contact.Phone;
            contact.Email = dto.Email ?? contact.Email;
            contact.Remark = dto.Remark ?? contact.Remark;
            contact.Modifier = modifier ?? contact.Modifier;
            contact.ModifyTime = DateTime.Now;

            await _contactRepository.UpdateAsync(contact);
        }

        public async Task DeleteAsync(int id) => await _contactRepository.DeleteAsync(id);

        private static ContactResponseDTO MapToResponseDTO(Contact contact)
        {
            return new ContactResponseDTO
            {
                ID = contact.ID,
                CustomerId = contact.CustomerId,
                ContactName = contact.ContactName,
                Position = contact.Position,
                Phone = contact.Phone,
                Email = contact.Email,
                Remark = contact.Remark,
                CreateTime = contact.CreateTime
            };
        }
    }
}