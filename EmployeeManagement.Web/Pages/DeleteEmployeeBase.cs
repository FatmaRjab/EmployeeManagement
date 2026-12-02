using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class DeleteEmployeeBase : ComponentBase
    {
        public Employee? Employee { get; set; }

        public string? ErrorMessage { get; set; }

        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Parameter]
        public string? Id { get; set; }

        protected override async Task OnInitializedAsync()
        {
            if (!int.TryParse(Id, out var employeeId))
            {
                ErrorMessage = "Employee not found.";
                return;
            }

            try
            {
                Employee = await EmployeeService.GetEmployee(employeeId);

                if (Employee == null)
                {
                    ErrorMessage = $"Employee with Id = {employeeId} not found.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Employee loading error: " + ex.Message;
            }
        }

        protected async Task DeleteEmployee()
        {
            if (Employee == null) return;

            try
            {
                await EmployeeService.DeleteEmployee(Employee.EmployeeId);
                NavigationManager.NavigateTo("/EmployeeList");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error deleting employee: " + ex.Message;
            }
        }
    }
}
