using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class EmployeeDetailsBase : ComponentBase
    {
        public Employee? Employee { get; set; }

        public string? ErrorMessage { get; set; }

        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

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

        public static string Initials(Employee employee)
        {
            var first = string.IsNullOrWhiteSpace(employee.FirstName) ? string.Empty : employee.FirstName[..1];
            var last = string.IsNullOrWhiteSpace(employee.LastName) ? string.Empty : employee.LastName[..1];
            var initials = (first + last).ToUpperInvariant();
            return string.IsNullOrEmpty(initials) ? "?" : initials;
        }
    }
}
