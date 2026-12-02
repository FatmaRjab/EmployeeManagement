using EmployeeManagement.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Web.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly HttpClient httpClient;

        public EmployeeService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return await httpClient.GetFromJsonAsync<Employee[]>("api/employees")
                ?? Array.Empty<Employee>();
        }

        public async Task<Employee?> GetEmployee(int id)
        {
            return await httpClient.GetFromJsonAsync<Employee>($"api/employees/{id}");
        }

        public async Task<Employee?> AddEmployee(Employee employee)
        {
            var response = await httpClient.PostAsJsonAsync("api/employees", employee);

            if (!response.IsSuccessStatusCode)
            {
                var details = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API ({(int)response.StatusCode}) : {details}");
            }

            return await response.Content.ReadFromJsonAsync<Employee>();
        }

        public async Task<Employee?> UpdateEmployee(Employee employee)
        {
            var response = await httpClient.PutAsJsonAsync($"api/employees/{employee.EmployeeId}", employee);

            if (!response.IsSuccessStatusCode)
            {
                var details = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API ({(int)response.StatusCode}) : {details}");
            }

            return await response.Content.ReadFromJsonAsync<Employee>();
        }

        public async Task DeleteEmployee(int id)
        {
            var response = await httpClient.DeleteAsync($"api/employees/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var details = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API ({(int)response.StatusCode}) : {details}");
            }
        }

        public async Task<IEnumerable<Employee>> SearchEmployees(string? name, Gender? gender)
        {
            var parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(name))
                parameters.Add($"name={Uri.EscapeDataString(name.Trim())}");

            if (gender.HasValue)
                parameters.Add($"gender={(int)gender.Value}");

            var url = "api/employees/search";
            if (parameters.Count > 0)
                url += "?" + string.Join("&", parameters);

            return await httpClient.GetFromJsonAsync<Employee[]>(url)
                ?? Array.Empty<Employee>();
        }
    }
}
