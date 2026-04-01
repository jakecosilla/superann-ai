using Microsoft.EntityFrameworkCore;
using SuperAnnAI.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace SuperAnnAI.Application.Common.Interfaces
{
    public interface ISuperAnnDbContext
    {
        DbSet<Employer> Employers { get; }
        DbSet<Employee> Employees { get; }
        DbSet<Contribution> Contributions { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
