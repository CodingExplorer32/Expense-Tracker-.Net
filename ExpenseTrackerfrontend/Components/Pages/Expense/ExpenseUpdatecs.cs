using Blazored.Toast.Services;
using ExpenseTrackerfrontend.Services;
using Microsoft.AspNetCore.Components;

namespace ExpenseTrackerfrontend.Components.Pages.Expense
{
    public class ExpenseUpdatecs : ComponentBase
    {
        [Parameter]
        public int Id { get; set; }

        protected Models.ExpenseModel? expense { get; set; }

        [Inject] protected IExpense ExpenseService { get; set; } = default!;
        [Inject] protected NavigationManager NavigationManager { get; set; } = default!;
        [Inject] protected IToastService ToastService { get; set; } = default!;
       protected ConfirmModal? confirmModal { get; set; }

        private bool _isLoaded = false;

     
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && !_isLoaded)
            {
                try
                {
                    expense = await ExpenseService.GetExpenseByIdAsync(Id);
                    _isLoaded = true;
                    StateHasChanged();
                }
                catch (Exception ex)
                {
                    ToastService.ShowError($"Failed to load expense: {ex.Message}");
                }
            }
        }
        protected void ShowConfirmModal()
        {
            confirmModal?.Open();
        }
        protected async Task HandleConfirm(bool confirmed)
        {
            if (confirmed)
            {
                await SaveChangesAsync();
            }
        }
         
        protected async Task SaveChangesAsync()
        {
            if (expense == null)
            {
                ToastService.ShowError("Expense data is missing!");
                return;
            }

            try
            {
                await ExpenseService.UpdateExpenseAsync(Id, expense);
                ToastService.ShowSuccess("Expense updated successfully!");
                NavigationManager.NavigateTo("/expenses", true);
            }
            catch (Exception ex)
            {
                ToastService.ShowError($"Failed to update expense: {ex.Message}");
            }
        }

        protected void OnCancel()
        {
            NavigationManager.NavigateTo("/expenses");
        }
    }
}
