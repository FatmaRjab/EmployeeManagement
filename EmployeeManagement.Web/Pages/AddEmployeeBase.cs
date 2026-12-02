using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class AddEmployeeBase : ComponentBase
    {
        public Employee Employee { get; set; } = new()
        {
            DateOfBrith = DateTime.Today.AddYears(-25)
        };

        public List<Department> Departments { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public bool IsSaving { get; set; }

        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

        [Inject]
        public IDepartmentService DepartmentService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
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
            ErrorMessage = null;
            IsSaving = true;

            try
            {
                Employee.Department = null;
                await EmployeeService.AddEmployee(Employee);
                NavigationManager.NavigateTo("/EmployeeList");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error creating employee: " + ex.Message;
            }
            finally
            {
                IsSaving = false;
            }
        }
    }
}
