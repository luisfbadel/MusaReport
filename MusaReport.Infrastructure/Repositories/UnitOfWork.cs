using MusaReport.Infrastructure.Storage;
using MusaReport.Application.Ports;

namespace MusaReport.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MusaReportDbContext _context;

        public UnitOfWork(MusaReportDbContext context)
        {
            _context = context;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
