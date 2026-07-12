using HRIS.Domain.Entities;

namespace HRIS.Application.Interfaces.Repositories
{
    public interface IUserRepo
    {
        Task<User?> GetByUsername(string userName, CancellationToken cancellationToken);
    }
}
