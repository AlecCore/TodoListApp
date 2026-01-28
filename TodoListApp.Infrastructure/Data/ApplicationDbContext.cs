using Microsoft.EntityFrameworkCore;
using TodoListApp.Core.Entities;

namespace TodoListApp.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<TodoList> TodoLists { get; set; }
        public DbSet<TodoListShare> TodoListShares { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TodoList>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            });
            
            modelBuilder.Entity<TodoListShare>(entity =>
            {
                entity.HasKey(e => new { e.TodoListId, e.UserId });

                entity.HasOne(e => e.TodoList)
                    .WithMany(tl => tl.SharedWithUsers)
                    .HasForeignKey(e => e.TodoListId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
