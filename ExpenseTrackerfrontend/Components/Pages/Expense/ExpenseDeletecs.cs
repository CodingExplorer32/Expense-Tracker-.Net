using Blazored.Toast.Services;
using ExpenseTrackerfrontend.Services;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace ExpenseTrackerfrontend.Components.Pages.Expense
{
    public class ExpenseDeletecs:ComponentBase
    {
        [Parameter]
        public int Id { get; set; }

        protected Models.ExpenseModel? expense { get; set; }

        [Inject]
        protected IExpense ExpenseService { get; set; } = default!;

        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        protected IToastService ToastService { get; set; } = default!;
        protected ConfirmModal? confirmModal { get; set; }
        protected void ShowConfirmation()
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
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                expense = await ExpenseService.GetExpenseByIdAsync(Id);
                StateHasChanged();
            }
        } 
        
        protected async Task SaveChangesAsync()
        {
            if(expense == null)
            {
                ToastService.ShowWarning("No expense");
                return;
            }
            try
            {
                await ExpenseService.DeleteExpenseAsync(Id);
                ToastService.ShowSuccess("Expense deleted successfully!");
                NavigationManager.NavigateTo("/expenses", true);
            }
            catch (Exception ex)
            {
                ToastService.ShowError($"Failed due to {ex}");
            }
        }
        protected void OnCancel()
        {
            NavigationManager.NavigateTo("/expenses");
        }
    }
}
