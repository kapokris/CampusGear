using Microsoft.EntityFrameworkCore;

namespace CampusGear.models
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {

        }
        public DbSet<User> Users { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }

        public DbSet<LateFee> LateFees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasData(
               new User
               {
                   UserId = 201,
                   FirstName = "James",
                   LastName = "Smith",
                   Email = "smith@example.com",
                   StudentNumber = "991155556"
               },
                new User
                {
                    UserId = 202,
                    FirstName = "Eve",
                    LastName = "Smith",
                    Email = "eve@example.com",
                    StudentNumber = "991177772"
                });
            modelBuilder.Entity<Category>().HasData(
               new Category
               {
                   CategoryId = 101,
                   CategoryName = "Electronics"
               }
           );
            modelBuilder.Entity<Equipment>().HasData(
                new Equipment
                {
                    EquipmentId = 101,
                    EquipmentName = "Laptop",
                    CategoryId = 101,
                    Description = "Dell Laptop",
                    Location = "Room 101",
                    Condition = "Good",
                    IsAvailable = true
                },
                new Equipment
                {
                    EquipmentId = 102,
                    EquipmentName = "Camera",
                    CategoryId = 101,
                    Description = "Canon Camera",
                    Location = "Room 102",
                    Condition = "Good",
                    IsAvailable = true
                }
            );



        }

    }
}
