using KZYHDotNetTraining.RestApi.DataModel;
using Microsoft.EntityFrameworkCore;

namespace KZYHDotNetTraining.RestApi.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public virtual DbSet<ToDoDataModel> Tbl_ToDo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ToDoDataModel>()
                .HasKey(e => e.ToDoId);
        }

    }
}
