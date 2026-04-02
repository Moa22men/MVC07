using MVC07.Models;

namespace MVC07.Repositories
{
    public interface IUnitOfWork
    {
        #region MyRegion
        List<EmployeeSystem> Employees { get; }
        void Save();

        #endregion

    }
}
