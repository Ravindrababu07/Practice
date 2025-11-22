using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Infrastructure.Internal;

namespace DataBase
{
    public class PracticeDbContext : DbContext
    {

        public PracticeDbContext() { }
        public PracticeDbContext(DbContextOptions<PracticeDbContext> options) : base(options)
        {
        }
        public PracticeDbContext GetDBContext(string connectionString)
        {
            if (!string.IsNullOrEmpty(connectionString))
            {
                var optionsBuilder = new DbContextOptionsBuilder<PracticeDbContext>();
                optionsBuilder.UseSqlServer(connectionString);
                return new PracticeDbContext(optionsBuilder.Options);
            }
            else
            {
                throw new ArgumentNullException("ConnectionString is Empty");
            }
        }
    }
}
