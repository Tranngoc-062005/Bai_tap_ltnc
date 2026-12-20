using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QLTV.DataAccess
{
    /// <summary>
    /// Giup lenh "dotnet ef" tao duoc QLTVDBContext luc thiet ke (migrations add / update-database).
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<QLTVDBContext>
    {
        public QLTVDBContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<QLTVDBContext>()
                .UseSqlServer(QLTVDBContext.DefaultConnectionString)
                .Options;
            return new QLTVDBContext(options);
        }
    }
}
