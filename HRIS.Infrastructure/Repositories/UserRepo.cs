using HRIS.Application.Interfaces.Repositories;
using HRIS.Domain.Entities;
using HRIS.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace HRIS.Infrastructure.Repositories
{
    internal class UserRepo : IUserRepo
    {
        private readonly HRISContext _hrisContext;

        public UserRepo(HRISContext hrisContext)
        {
            this._hrisContext = hrisContext;
        }

        public async Task<User?> GetByUsername(string userName, CancellationToken cancellationToken)
        {
            var user = await _hrisContext.Users
                .FirstOrDefaultAsync(u => u.Username == userName, cancellationToken);

            return user;
        }
    }
}
