using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SGTAcademia.Repository.Context
{
  
    public class AcademiaDbContextFactory : IDesignTimeDbContextFactory<AcademiaDbContext>
    {
        public AcademiaDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AcademiaDbContext>();

            
            optionsBuilder.UseMySQL("server=localhost;port=3306;user=root;password=;database=academia_db;");

            return new AcademiaDbContext(optionsBuilder.Options);
        }
    }
}