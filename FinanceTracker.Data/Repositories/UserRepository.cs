using FinanceTracker.Application.Interfaces;
using FinanceTracker.Domain.Data;
using FinanceTracker.DomainEntitites.entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTracker.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _appDbContext;
        public UserRepository(AppDbContext appDbContext) 
        {
            _appDbContext = appDbContext;
        }
        public Task<User?> GetUserByEmailAsync(string email)
        {
            return _appDbContext.users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public Task<User?> GetUserByIdAsync(Guid userId)
        {
            return _appDbContext.users.FirstOrDefaultAsync(u => u.UserId == userId);
        }
        public async Task AddUserAsync(User user)
        {
             await _appDbContext.users.AddAsync(user).AsTask();
        }
        public Task<bool> UserExistsAsync(string email)
        {
            return _appDbContext.users.AnyAsync(u=>u.Email==email);
        }
        public  Task SaveChangesasync()
        {
            return _appDbContext.SaveChangesAsync();
        }
    }
}
