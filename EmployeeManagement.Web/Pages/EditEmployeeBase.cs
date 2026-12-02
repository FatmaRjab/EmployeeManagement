using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class EditEmployeeBase : ComponentBase
    {
        public Employee? Employee { get; set; }

        public List<Department> Departments { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public bool IsSaving { get; set; }

        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

        [Inject]
        public IDepartmentService DepartmentService { get; set; } = default!;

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
            }
            catch (Exception ex)
            {
                ErrorMessage = "Employee loading error: " + ex.Message;
                return;
            }

            if (Employee == null)
            {
                ErrorMessage = $"Employee with Id = {employeeId} not found.";
                return;
            }

            try
            {
                Departments = (await DepartmentService.GetDepartments()).ToList();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Departments loading error: " + ex.Message;
            }
        }

        protected async Task HandleValidSubmit()
        {
            if (Employee == null) return;

            ErrorMessage = null;
            IsSaving = true;

            try
            {
                Employee.Department = null;
                await EmployeeService.UpdateEmployee(Employee);
                NavigationManager.NavigateTo("/EmployeeList");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error updating employee: " + ex.Message;
            }
            finally
            {
                IsSaving = false;
            }
        }
    }
}
