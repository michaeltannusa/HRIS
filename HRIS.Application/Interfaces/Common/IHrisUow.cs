using HRIS.Application.Interfaces.Repositories;

namespace HRIS.Application.Interfaces.Common
{
    public interface IHrisUow : IDisposable
    {
        IUserRepo UserRepo { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
