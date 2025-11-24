using ExpenseTracker.Domain.Constracts;
using ExpenseTracker.Domain.Contracts;
using ExpenseTracker.Domain.Entities;
using Sieve.Models;

namespace ExpenseTracker.Services.ExpenseService
{

    public interface IExpenseService
    {
        Task<ExpenseDto> AddExpenseAsync(ExpenseDto expense, string userId);
        Task<List<ExpenseDto>> GetAllExpensesAsync(string userId);
        Task<ExpenseDto?> GetExpenseByIdAsync(int expenseId, string userId);
        Task<bool> DeleteExpenseAsync(int id, string userId);
        Task<List<ExpenseDto>> GetExpensesByCategoryAsync(string userId, ExpenseCategory category);
        Task<List<ExpenseDto>> GetExpensesByDateRangeAsync(string userId, DateTime startDate, DateTime endDate);
        Task<List<ExpenseDto>> GetRecentExpensesAsync(string userId, int count);
        Task<decimal> GetTotalExpensesAsync(string userId);
        Task<bool> UpdateExpenseAsync(int id, ExpenseDto expense, string userId);
        Task<List<ExpenseDto>> GetSpecificExpense(SieveModel sieveModel, string userId);
    }
}
    
