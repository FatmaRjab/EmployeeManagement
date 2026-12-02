using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class EmployeeListBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

        public IEnumerable<Employee>? Employees { get; set; }

        public string? ErrorMessage { get; set; }

        public string SearchName { get; set; } = string.Empty;

        public string GenderFilter { get; set; } = "all";

        public bool IsLoading { get; set; }

        public bool HasFilters =>
            !string.IsNullOrWhiteSpace(SearchName) || GenderFilter != "all";

        protected override async Task OnInitializedAsync()
        {
            await LoadEmployees();
        }

        protected async Task LoadEmployees()
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                Employees = (await EmployeeService.GetEmployees()).ToList();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Employee loading error: " + ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        protected async Task Search()
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                Gender? gender = null;
                if (GenderFilter != "all" && Enum.TryParse<Gender>(GenderFilter, out var parsed))
                {
                    gender = parsed;
                }

                Employees = (await EmployeeService.SearchEmployees(SearchName, gender)).ToList();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Search error: " + ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        protected async Task Reset()
        {
            SearchName = string.Empty;
            GenderFilter = "all";
            await LoadEmployees();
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
