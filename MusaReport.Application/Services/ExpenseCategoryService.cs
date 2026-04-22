using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;

namespace MusaReport.Application.Services
{
    public class ExpenseCategoryService : IExpenseCategoryService
    {
        private readonly IExpenseCategoryRepository _repository;

        public ExpenseCategoryService(IExpenseCategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            var categories = await _repository.GetActiveAsync();
            return categories.Select(x => x.Name).ToList();
        }

        public async Task CreateAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            var category = new ExpenseCategory
            {
                Name = name,
                IsActive = true
            };

            await _repository.AddAsync(category);
        }

        public async Task<List<ExpenseCategory>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
