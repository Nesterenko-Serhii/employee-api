using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EmployeeService.Models;
using EmployeeService.Repositories;

namespace EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService() : this(new EmployeeRepository())
        {
        }

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<Employee> GetEmployeeById(int id)
        {
            var root = await _repository.GetByIdAsync(id, CancellationToken.None);
            if (root == null)
                return null;
            root.Subordinates = await LoadSubordinates(root.ID, CancellationToken.None);
            return root;
        }

        public Task EnableEmployee(int id, bool enable)
        {
            return _repository.SetEnableAsync(id, enable, CancellationToken.None);
        }

        private async Task<List<Employee>> LoadSubordinates(int managerId, CancellationToken cancellationToken)
        {
            var list = new List<Employee>();
            var subordinates = await _repository.GetSubordinatesAsync(managerId, cancellationToken);
            foreach (var emp in subordinates)
            {
                emp.Subordinates = await LoadSubordinates(emp.ID, cancellationToken);
                list.Add(emp);
            }
            return list;
        }
    }
}
