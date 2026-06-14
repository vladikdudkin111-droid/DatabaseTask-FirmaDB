using DatabaseTask.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace DatabaseTask.Data
{
    public class FirmaDbContext : DbContext
    {
        public FirmaDbContext()
        {
        }
        public FirmaDbContext(DbContextOptions<FirmaDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=FirmaDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
            }
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Child> Children { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<JobTitle> JobTitles { get; set; }
        public DbSet<Vacation> Vacations { get; set; }
        public DbSet<SickLeave> SickLeaves { get; set; }
        public DbSet<HealthCheck> HealthChecks { get; set; }
        public DbSet<AccessRole> AccessRoles { get; set; }
        public DbSet<EmployeeAccess> EmployeeAccesses { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetLoan> AssetLoans { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<AnonymousTip> AnonymousTips { get; set; }
    }
}