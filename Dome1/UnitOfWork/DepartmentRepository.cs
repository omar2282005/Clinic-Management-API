using Dome1.Data;
using Dome1.Models;

namespace Dome1.Repositories
{
    public class DepartmentRepository
        : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ClinicDbContext context)
            : base(context)
        {
        }
    }
}