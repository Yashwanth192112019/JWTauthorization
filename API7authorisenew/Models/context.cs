using Microsoft.EntityFrameworkCore;

namespace API7authorisenew.Models
{
    public class context : DbContext
    {
        public context() { }

        public context(DbContextOptions<context> options) : base(options)
        {

        }


        public DbSet<user> users { get; set; }

        public DbSet<icecream> icecreams { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("data source = YASH_MALLADI; database = icecream; integrated security = true; trustservercertificate = true;");


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<user>()
                .HasData(new user() { Id = 1, Name = "yashwanth", Email = "yashwanthmalladi9@gmail.com", Password = "123321", role = "Admin" },
                new user() { Id = 2, Name = "magesh", Email = "magesh@gmail.com", Password = "123321", role = "User" });

            modelBuilder.Entity<icecream>()
                .HasData(new icecream() { IceId = 1, IceName = "butterscoitch", scoops = 2 },
                new icecream() { IceId = 2, IceName = "chcocloate", scoops = 3 },
                new icecream() { IceId = 3, IceName = "Mango", scoops = 1 },
                new icecream() { IceId = 4, IceName = "vanilla", scoops = 9 });
        }

    }
}
