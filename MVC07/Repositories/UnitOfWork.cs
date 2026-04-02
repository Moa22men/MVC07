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


    }
}
