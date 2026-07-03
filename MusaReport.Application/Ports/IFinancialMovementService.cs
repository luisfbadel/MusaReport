using MusaReport.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.Ports
{
    public interface IFinancialMovementService
    {
        Task GenerateFromReportEntry(ReportEntry reportEntry);
    }
}
