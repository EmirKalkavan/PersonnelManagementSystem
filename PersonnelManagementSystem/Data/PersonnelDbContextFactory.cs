using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonnelManagementSystem.Data
{
    public class PersonnelDbContextFactory : IDesignTimeDbContextFactory<PersonnelDbContext>
    {
        public PersonnelDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PersonnelDbContext>();
            optionsBuilder.UseSqlServer("Server=AWRADLEX\\MSSQLSERVER02;Database=PersonnelDb;Trusted_Connection=True;TrustServerCertificate=True;");
            return new PersonnelDbContext(optionsBuilder.Options);
        }
    }
}