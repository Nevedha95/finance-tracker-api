using FinanceTracker.DomainEntitites.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTracker.Application.Interfaces
{
    public interface IUserRepository
    {
        public Task<User?> GetUserByEmailAsync(string email);
        public Task<User?> GetUserByIdAsync(Guid userId);
        public Task AddUserAsync(User user);
       public Task<bool> UserExistsAsync(string email); 
        public Task SaveChangesasync();
        
    }
}
