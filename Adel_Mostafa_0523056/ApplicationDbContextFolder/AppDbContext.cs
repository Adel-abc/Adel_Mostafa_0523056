using System.Security.Permissions;
using Adel_Mostafa_0523056.Models;
using Microsoft.EntityFrameworkCore;

namespace Adel_Mostafa_0523056.ApplicationDbContextFolder
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Coach> coaches { get; set; }
        public DbSet<Team> teams { get; set; }
        public DbSet<Player> players { get; set; }
        public DbSet<Competition> competitions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coach>().HasOne(x => x.teamCoach).WithOne(x => x.coach);
            modelBuilder.Entity<Team>().HasMany(x => x.players).WithOne(x => x.teamPlayer);
            modelBuilder.Entity<Team>().HasMany(x => x.competitions).WithMany(x => x.teamsList);

            modelBuilder.Entity<Team>().HasData
            (
                new Team { ID = 1, Name = "Team one", City = "Cairo", CoachID = 1 },
                new Team { ID = 2, Name = "Team Two", City = "Giza", CoachID = 2 },
                new Team { ID = 3, Name = "Team Three", City = "Alex", CoachID = 3, }
            );
            modelBuilder.Entity<Player>().HasData
            (
                new Player { ID = 1, FullName = "Mohamed Salah", Age = 37, Position = "Right Wing", TeamID = 1 },
                new Player { ID = 2, FullName = "Mohamed El-Neny", Age = 31, Position = "Attacker", TeamID = 1 },
                new Player { ID = 3, FullName = "Ziad", Age = 31, Position = "Attacker", TeamID = 2 },
                new Player { ID = 4, FullName = "Adel Mostafa", Age = 20, Position = "Player", TeamID = 3 }
            );
            modelBuilder.Entity<Competition>().HasData
            (
                new Competition { ID = 1, Title = "Local", Location = "Cairo", _Date = DateTime.MinValue }
            );
            modelBuilder.Entity<Coach>().HasData
            (
                new Coach { ID = 1, Name = "Ahmed", ExperienceYears = 14, Specialization = "Football" },
                new Coach { ID = 2, Name = "Hossam", ExperienceYears = 20, Specialization = "Football" },
                new Coach { ID = 3, Name = "Mohamed", ExperienceYears = 10, Specialization = "Basketball" },
                new Coach { ID = 4, Name = "Yasser", ExperienceYears = 3, Specialization = "Volly" },
                new Coach { ID = 5, Name = "Mohamed", ExperienceYears = 8, Specialization = "Basketball" }
            );

        }
    }
}
