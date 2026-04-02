using MVC07.Models;

namespace MVC07.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        #region Unit of Work
        public List<EmployeeSystem> Employees { get; set; } = new();

        public void Save()
        {

        }
        #endregion

        #region Unit of Work With Lazy Implementation
        private List<EmployeeSystem> _employees;

        public List<EmployeeSystem> Employees1
        {
            get
            {
                if (_employees == null)
                    _employees = new List<EmployeeSystem>();

                return _employees;
            }
        }

        #endregion


    }
}
