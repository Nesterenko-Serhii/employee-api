using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EmployeeService.Models;

namespace EmployeeService.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<IReadOnlyList<Employee>> GetSubordinatesAsync(int managerId, CancellationToken cancellationToken);

        Task SetEnableAsync(int id, bool enable, CancellationToken cancellationToken);
    }
}
