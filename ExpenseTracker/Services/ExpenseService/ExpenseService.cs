using AutoMapper;
using ExpenseTracker.Domain.Constracts;
using ExpenseTracker.Domain.Contracts;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Repository;
using Sieve.Models;

namespace ExpenseTracker.Services.ExpenseService
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly IMapper _mapper;

        public ExpenseService(IExpenseRepository expenseRepository, IMapper mapper)
        {
            _expenseRepository = expenseRepository;
            _mapper = mapper;
        }

        public async Task<ExpenseDto> AddExpenseAsync(ExpenseDto expense, string userId)
        {
            var entity = _mapper.Map<Expense>(expense);

            if (!Enum.TryParse<ExpenseCategory>(expense.Category, out var category))
                throw new ArgumentException("Invalid category");

            entity.Category = category;
            entity.UserId = userId;

            var saved = await _expenseRepository.AddExpenseAsync(entity, userId);
            return _mapper.Map<ExpenseDto>(saved);
        }

        public async Task<List<ExpenseDto>> GetAllExpensesAsync(string userId)
        {
            var list = await _expenseRepository.GetAllExpensesAsync(userId);
            return _mapper.Map<List<ExpenseDto>>(list);
        }

        public async Task<ExpenseDto?> GetExpenseByIdAsync(int expenseId, string userId)
        {
            var entity = await _expenseRepository.GetExpenseByIdAsync(expenseId, userId);
            return entity == null ? null : _mapper.Map<ExpenseDto>(entity);
        }

        public async Task<bool> DeleteExpenseAsync(int id, string userId)
            => await _expenseRepository.DeleteExpenseAsync(id, userId);

        public async Task<List<ExpenseDto>> GetExpensesByCategoryAsync(string userId, ExpenseCategory category)
        {
            var list = await _expenseRepository.GetExpensesByCategoryAsync(userId, category);
            return _mapper.Map<List<ExpenseDto>>(list);
        }

        public async Task<List<ExpenseDto>> GetExpensesByDateRangeAsync(string userId, DateTime startDate, DateTime endDate)
        {
            var list = await _expenseRepository.GetExpensesByDateRangeAsync(userId, startDate, endDate);
            return _mapper.Map<List<ExpenseDto>>(list);
        }

        public async Task<List<ExpenseDto>> GetRecentExpensesAsync(string userId, int count)
        {
            var list = await _expenseRepository.GetRecentExpensesAsync(userId, count);
            return _mapper.Map<List<ExpenseDto>>(list);
        }

        public async Task<decimal> GetTotalExpensesAsync(string userId)
            => await _expenseRepository.GetTotalExpensesAsync(userId);

        public async Task<bool> UpdateExpenseAsync(int id, ExpenseDto expense, string userId)
        {
            var entity = _mapper.Map<Expense>(expense);

            if (!Enum.TryParse<ExpenseCategory>(expense.Category, out var category))
                throw new ArgumentException("Invalid category");

            entity.Category = category;
            entity.UserId = userId;

            var updated = await _expenseRepository.UpdateExpenseAsync(id, entity, userId);
            return updated != null;
        }

        public async Task<List<ExpenseDto>> GetSpecificExpense(SieveModel sieveModel, string userId)
        {
            var list = await _expenseRepository.GetSpecificExpense(sieveModel, userId);
            return _mapper.Map<List<ExpenseDto>>(list);
        }
    }
}
