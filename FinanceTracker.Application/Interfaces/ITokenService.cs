using FinanceTracker.DomainEntitites.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTracker.Application.Interfaces
{
    public interface ITokenService
    {
        public string GenerateToken(Guid userId, string email);
    }
}
