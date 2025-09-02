using Microsoft.EntityFrameworkCore;

namespace NEWAPIAssess.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Event> events {  get; set; }

        public DbSet<Session> sessions { get; set; }

        public DbSet<Participant> participants { get; set; }

        public DbSet<User> users { get; set; }

        public DbSet<User> sessionparticipants { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("data source = YASH_MALLADI; database = ases; integrated security = true; trustservercertificate = true;");


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User> ().ToTable("users");
            modelBuilder.Entity<Event>().ToTable("Events");
            modelBuilder.Entity<Session>().ToTable("Sessions");
            modelBuilder.Entity<Participant>().ToTable("Participannts");


            modelBuilder.Entity<sessionparticipant>()
                .HasKey(sp => new { sp.SessionId, sp.participantId });

            modelBuilder.Entity<sessionparticipant>()
                .HasOne(sp => sp.session)
                .WithMany(s => s.sessionparticipants)
                .HasForeignKey(sp => sp.SessionId);

            modelBuilder.Entity<sessionparticipant>()
                .HasOne(sp => sp.Participant)
                .WithMany(p => p.sessionparticipants)
                .HasForeignKey(sp => sp.participantId);


            modelBuilder.Entity<Event>()
                .HasKey(a => a.EventID);


            modelBuilder.Entity<Event>()
                .HasIndex(a => a.EventID)
                .IsUnique();

            modelBuilder.Entity<Session>()
                .HasIndex(a => a.SessionId)
                .IsUnique();

            modelBuilder.Entity<Participant>()
                .HasIndex(a => a.Email)
                .IsUnique();


            modelBuilder.Entity<Participant>()
                .HasIndex(a => a.Phone)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasData(new User { Id = 1, Email = "yashwanrh@gmail.com", Name = "yashu", Password = "123321", Role = "Admin" },
                new User { Id = 2, Email = "bbb@gmail.com", Name = "bbb", Password = "123321", Role = "Participant" });

            modelBuilder.Entity<Event>()
                .HasData(new Event { Title = "circus", Date = new DateTime(2005, 11, 09), Description = "MAny sessions here", EventID = 1, Location = "bangalore" },
                new Event { Title = "exhibition", Date = new DateTime(2007, 9, 11), Description = "gifts are available", EventID = 2, Location = "chennai" });

            modelBuilder.Entity<Session>()
                .HasData(new Session { Title = "throw knife", endtime = new DateTime(2025, 11, 20, 7, 7, 7), EventId = 1, SessionId = 1, Speaker = "jawant", starttime = new DateTime(2025, 11, 20, 1, 1, 1) },
                new Session { Title = "flying saucer", endtime = new DateTime(2025, 11, 20, 1, 1, 1), EventId = 2, SessionId = 2, Speaker = "tharubn", starttime = new DateTime(2025, 11, 20, 1, 1, 1)});

            modelBuilder.Entity<Participant>()
                .HasData(new Participant { Name = "ppp", Email = "ppp@gmail.com", partcicpantId = 1, Phone = "8985716888" },
                new Participant { Name = "ddd", Email = "ddd@gmail.com", partcicpantId = 2, Phone = "8292038292" });

            modelBuilder.Entity<sessionparticipant>()
                .HasData(new sessionparticipant { participantId = 1, SessionId = 2 },
                new sessionparticipant { participantId = 2, SessionId = 1 });
        }

    }
}
