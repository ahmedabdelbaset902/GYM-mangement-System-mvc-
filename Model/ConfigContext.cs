using Microsoft.EntityFrameworkCore;
using Admin_Panal.Model;
namespace Admin_Panal.Model

{
    public class ConfigContext : DbContext
    {
        public ConfigContext(DbContextOptions<ConfigContext> options) : base(options)
        {
        }

        public ConfigContext()
        {
        }

        public virtual  DbSet<EmployeeModel> TbEmployee { get; set; }
        public virtual DbSet<Customers> TbCustomers { get; set; }

        public DbSet<Expenses> TbExpenses { get; set; }



        protected  override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        protected  override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<string>().HaveMaxLength(400);
            configurationBuilder.Properties<decimal>().HaveColumnType("decimal(8,2)");
            configurationBuilder.Properties<DateTime>().HaveColumnType("DateTime");
        }
    }
}
