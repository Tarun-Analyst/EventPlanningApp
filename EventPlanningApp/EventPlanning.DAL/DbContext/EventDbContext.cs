using Microsoft.EntityFrameworkCore;
using EventPlanning.DAL.Models;

namespace EventPlanning.DAL.DbContext
{
    public class EventDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public EventDbContext(DbContextOptions<EventDbContext> options)
            : base(options) { }

        public DbSet<Event> Events { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>().ToTable("Events");
            base.OnModelCreating(modelBuilder);
        }
    }
}