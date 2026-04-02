using Microsoft.EntityFrameworkCore;
using MVC07.Models;
using System.Collections.Generic;

namespace MVC07.Data
{
    #region DbContext

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
    #endregion

}
