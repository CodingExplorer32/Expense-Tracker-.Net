using ExpenseTracker.Domain.Contracts;
using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Sieve.Models;
using Sieve.Services;

namespace ExpenseTracker.Repository
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly SieveProcessor _sieveProcessor;

        public ExpenseRepository(ApplicationDbContext context, SieveProcessor sieveProcessor)
        {
            _context = context;
            _sieveProcessor = sieveProcessor;
        }

        public async Task<Expense> AddExpenseAsync(Expense expense, string userId)
        {
            expense.UserId = userId;
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task<Expense?> GetExpenseByIdAsync(int expenseId, string userId)
            => await _context.Expenses.FirstOrDefaultAsync(e => e.Id == expenseId && e.UserId == userId);

        public async Task<List<Expense>> GetAllExpensesAsync(string userId)
            => await _context.Expenses.Where(e => e.UserId == userId).ToListAsync();

        public async Task<bool> DeleteExpenseAsync(int id, string userId)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (expense == null) return false;
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Expense>> GetExpensesByCategoryAsync(string userId, ExpenseCategory category)
            => await _context.Expenses.Where(e => e.UserId == userId && e.Category == category).ToListAsync();

        public async Task<List<Expense>> GetExpensesByDateRangeAsync(string userId, DateTime startDate, DateTime endDate)
            => await _context.Expenses
                             .Where(e => e.UserId == userId && e.Date >= startDate && e.Date <= endDate)
                             .ToListAsync();

        public async Task<List<Expense>> GetRecentExpensesAsync(string userId, int count)
            => await _context.Expenses.Where(e => e.UserId == userId)
                                      .OrderByDescending(e => e.Date)
                                      .Take(count)
                                      .ToListAsync();

        public async Task<decimal> GetTotalExpensesAsync(string userId)
            => await _context.Expenses.Where(e => e.UserId == userId).SumAsync(e => e.Amount);

        public async Task<Expense?> UpdateExpenseAsync(int id, Expense expense, string userId)
        {
            var existing = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (existing == null) return null;

            existing.Title = expense.Title;
            existing.Amount = expense.Amount;
            existing.Description = expense.Description;
            existing.Date = expense.Date;
            existing.Category = expense.Category;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<List<Expense>> GetSpecificExpense(SieveModel sieveModel, string userId)
        {
            var expenses = _context.Expenses.Where(e => e.UserId == userId).AsQueryable();
            expenses = _sieveProcessor.Apply(sieveModel, expenses);
            return await expenses.ToListAsync();
        }

        public async Task<List<Expense?>> GetSearchExpense(string userId, string searchTerm)
        {
            var expenses = await _context.Expenses
                .Where(e => e.UserId == userId &&
                            (e.Title.Contains(searchTerm) ||
                             (e.Description != null && e.Description.Contains(searchTerm))))
                .ToListAsync();

            return expenses!;
        }

    }
}

