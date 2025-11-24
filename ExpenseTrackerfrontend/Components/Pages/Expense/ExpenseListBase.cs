using Blazored.Toast.Services;
using ExpenseTrackerfrontend.Models;
using ExpenseTrackerfrontend.Services;
using Microsoft.AspNetCore.Components;

namespace ExpenseTrackerfrontend.Components.Pages.Expense
{
    public class ExpenseListBase : ComponentBase
    {

        [Inject] private IExpense ExpenseService { get; set; } = default!;
        [Inject] private NavigationManager NavigationManager { get; set; } = default!;
        [Inject] private IToastService ToastService { get; set; } = default!;

        protected IEnumerable<ExpenseModel> Expenses { get; set; } = new List<ExpenseModel>();
        private bool _loaded = false;
        protected string searchTerm { get; set; } = "";
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && !_loaded)
            {
                await LoadExpenses();
                _loaded = true;
                StateHasChanged();
            }
        }

        private async Task LoadExpenses()
        {
            try
            {
                Expenses = await ExpenseService.GetAllExpensesAsync();
                if (!Expenses.Any())
                {
                    ToastService.ShowInfo("No expenses found.");
                }
            }
            catch (Exception ex)
            {
                ToastService.ShowError($"Failed to load expenses: {ex.Message}");
            }
        }

        protected async void GoToAddExpense()
        {
            await Task.Yield(); // allow Blazor to finish any pending tasks
            NavigationManager.NavigateTo("add-expense", true);
        }
        protected void EditExpense(int expenseId)
        {
            NavigationManager.NavigateTo($"edit-expense/{expenseId}");
        }

        protected void DeleteExpense(int expenseId)
        {
            NavigationManager.NavigateTo($"delete-expense/{expenseId}");
        }
        protected decimal TotalExpenseAmount { get; set; }

        protected async Task LoadTotalExpenses()
        {
            var response = await ExpenseService.GetTotalExpensesAsync();
            TotalExpenseAmount = response;
        }
        protected async Task GetSearch(string searchTerm)
        {
            if (!string.IsNullOrEmpty(searchTerm))
            {
                Expenses = await ExpenseService.GetSearchExpense(searchTerm);
            }
            
        }
       

    }
}
