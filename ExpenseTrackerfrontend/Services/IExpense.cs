using ExpenseTrackerfrontend.Models;

namespace ExpenseTrackerfrontend.Services
{
    public interface IExpense
    {
        Task<ExpenseModel> AddExpenseAsync(ExpenseModel expense);
        Task<IEnumerable<ExpenseModel>> GetAllExpensesAsync();
        Task<ExpenseModel?> GetExpenseByIdAsync(int Id);
        Task<bool> DeleteExpenseAsync(int Id);
        Task<decimal> GetTotalExpensesAsync();
        Task<bool> UpdateExpenseAsync(int id, ExpenseModel expense);
        //Task<List<ExpenseModel>> GetSpecificExpense(SieveModel sieveModel);
        Task<IEnumerable<ExpenseModel>> GetSearchExpense(string searchTerm);
    }
}
