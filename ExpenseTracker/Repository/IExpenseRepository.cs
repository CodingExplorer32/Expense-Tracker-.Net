using ExpenseTracker.Domain.Entities;
using Sieve.Models;

namespace ExpenseTracker.Repository
{
    public interface IExpenseRepository
    {
        Task<List<Expense>> GetAllExpensesAsync(string userId);
        Task<Expense?> GetExpenseByIdAsync(int expenseId, string userId);
        Task<Expense> AddExpenseAsync(Expense expense, string userId);
        Task<Expense?> UpdateExpenseAsync(int id, Expense expense, string userId);
        Task<bool> DeleteExpenseAsync(int id, string userId);
        Task<decimal> GetTotalExpensesAsync(string userId);
        Task<List<Expense>> GetExpensesByDateRangeAsync(string userId, DateTime startDate, DateTime endDate);
        Task<List<Expense>> GetExpensesByCategoryAsync(string userId, ExpenseCategory category);
        Task<List<Expense>> GetRecentExpensesAsync(string userId, int count);
        Task<List<Expense>> GetSpecificExpense(SieveModel sieveModel, string userId);
        Task<List<Expense?>> GetSearchExpense(string userId, string searchTerm);
    }
}
