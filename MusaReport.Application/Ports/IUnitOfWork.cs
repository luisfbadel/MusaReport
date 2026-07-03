using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.Ports
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}
