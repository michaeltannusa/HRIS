using HRIS.Application.Interfaces.Common;
using HRIS.Application.Interfaces.Repositories;
using HRIS.Infrastructure.Context;

namespace HRIS.Infrastructure.Common
{
    internal class HrisUow : IHrisUow
    {
        private readonly HRISContext _context;
        public IUserRepo UserRepo { get; }

        public HrisUow(HRISContext context, IUserRepo userRepo)
        {
            this._context = context;
            UserRepo = userRepo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
