using Blazored.Toast.Services;
using ExpenseTrackerfrontend.Models;
using ExpenseTrackerfrontend.Services;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace ExpenseTrackerfrontend.Components.Pages
{
    public class LoginBase : ComponentBase
    {
        protected LoginModel loginModel = new( );
        protected string message = string.Empty;

        [Inject]
        public IAuthService AuthService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        public IToastService ToastService { get; set; } = default!;
        protected async Task HandleLogin()
        {
            var response = await AuthService.Login(loginModel);

            if (response)
            {
                ToastService.ShowSuccess("Logged in Successfully");
                NavigationManager.NavigateTo("/expenses");
            }
            else
            {
                ToastService.ShowError("Unable to login");
                message = "Invalid login credentials";
            }
        }
    }
}
