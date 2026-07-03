using MusaReport.Application.DTOs;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;


namespace MusaReport.Application.Services
{
    public class FinancialSummaryService
    {
        private readonly IFinancialMovementRepository _repository;
        private readonly IExpenseCategoryRepository _categoryRepository;
        private readonly IReportRepository _reportRepository;
        private readonly IProfessionalRepository _professionalRepository;

        public FinancialSummaryService(IFinancialMovementRepository repository, 
            IExpenseCategoryRepository categoryRepository,
            IReportRepository reportRepository,
            IProfessionalRepository professionalRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _reportRepository = reportRepository;
            _professionalRepository = professionalRepository;
        }

        public async Task<FinancialSummaryDto> GetSummary(DateTime from, DateTime to)
        {
            var movements = await _repository.GetByDateRangeAsync(from, to);
            
            System.Diagnostics.Debug.WriteLine($"Movimientos encontrados: {movements.Count}");

            return new FinancialSummaryDto
            {
                TotalIncome = movements
                    .Where(x => x.Type == MovementType.Income)
                    .Sum(x => x.Amount),

                TotalCost = movements
                    .Where(x => x.Type == MovementType.Cost)
                    .Sum(x => x.Amount),

                TotalExpense = movements
                    .Where(x => x.Type == MovementType.Expense)
                    .Sum(x => x.Amount)
            };
        }

        public async Task<List<FinancialMovement>> GetMovements(DateTime from, DateTime to)
        {
            return await _repository.GetByDateRangeAsync(from, to);
        }

        public async Task<List<FinancialMovementExportDto>> GetMovementsForExport(DateTime from, DateTime to)
        {
            var movements = await _repository.GetByDateRangeAsync(from, to);
            var categories = await _categoryRepository.GetAllAsync();

            var result = new List<FinancialMovementExportDto>();

            foreach (var m in movements)
            {
                var categoryName = categories
                    .FirstOrDefault(c => c.Id == m.ExpenseCategoryId)?.Name ?? "";

                string detail = "";

                // 🔹 CASO: VIENE DE UNA VENTA (tiene ReferenceId)
                if (m.ReferenceId != null)
                {
                    var report = await _reportRepository.GetByIdAsync(m.ReferenceId.Value);

                    if (report != null)
                    {
                        // Servicios
                        var services = report.Services?
                            .Select(s => s.ServiceNameSnapshot) ?? Enumerable.Empty<string>();

                        // Productos
                        var products = report.Products?
                            .Select(p => $"{p.ProductNameSnapshot} x{p.Quantity}") ?? Enumerable.Empty<string>();

                        // Profesional
                        var professional = await _professionalRepository.GetByIdAsync(report.ProfessionalId);

                        if (m.Type == MovementType.Income)
                        {
                            detail = string.Join(", ", services.Concat(products));
                        }
                        else if (m.Type == MovementType.Cost)
                        {
                            detail = $"Estilista: {professional?.FullName}";
                        }
                    }
                }
                // 🔹 CASO: GASTO MANUAL
                else if (m.Type == MovementType.Expense)
                {
                    detail = m.Observation;
                }

                result.Add(new FinancialMovementExportDto
                {
                    Date = m.Date,
                    Type = m.Type.ToString(),
                    Category = categoryName,
                    Origin = m.Origin.ToString(),
                    Value = m.Type == MovementType.Income ? m.Amount : -m.Amount,
                    Observation = m.Observation,
                    Detail = detail
                });
            }

            return result;
        }
    }
}
