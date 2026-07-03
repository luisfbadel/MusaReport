using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Services
{
    public class ExpenseCategoryService : IExpenseCategoryService
    {
        private readonly IExpenseCategoryRepository _repository;

        public ExpenseCategoryService(IExpenseCategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ExpenseCategory>> GetAllAsync()
                => await _repository.GetAllAsync();

        public async Task CreateAsync(string name, MovementType type)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("El nombre es obligatorio");

            var exists = await _repository.ExistsByNameAsync(name);

            if (exists)
                throw new Exception("Ya existe una categoría con ese nombre");

            var category = new ExpenseCategory(name, type);

            await _repository.AddAsync(category);
        }

        public async Task UpdateNameAsync(Guid id, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new Exception("El nombre es obligatorio");

            var category = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Categoría no encontrada");

            var exists = await _repository.ExistsByNameAsync(newName);

            if (exists && category.Name != newName)
                throw new Exception("Ya existe una categoría con ese nombre");

            category.SetName(newName);

            await _repository.UpdateAsync(category);
        }

        public async Task DeleteAsync(Guid id)
        {
            var category = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Categoría no encontrada");

            category.Deactivate();

            await _repository.UpdateAsync(category);
        }

        public async Task ActivateAsync(Guid id)
        {
            var category = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Categoría no encontrada");

            category.Activate();

            await _repository.UpdateAsync(category);
        }
    }
}
