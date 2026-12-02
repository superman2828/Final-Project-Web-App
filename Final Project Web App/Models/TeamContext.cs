using Microsoft.EntityFrameworkCore;
namespace Final_Project_Web_App.Models
{
    public class TeamContext : DbContext
    {

        public TeamContext(DbContextOptions<TeamContext> options) : base(options)
        {
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }
        public DbSet<Teams> Teams { get; set; }
        public DbSet<Division> Divisions { get; set; }

        public DbSet<Conference> Conferences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Division>().HasData(
                new Division { divisionId = 1, divisionName = "North" },
                new Division { divisionId = 2, divisionName = "East" },
                new Division { divisionId = 3, divisionName = "South" },
                new Division { divisionId = 4, divisionName = "West" }
            );
            modelBuilder.Entity<Conference>().HasData(
                new Conference { conferenceId = 1, ConferenceName = "AFC" },
                new Conference { conferenceId = 2, ConferenceName = "NFC" }
            );

            modelBuilder.Entity<Teams>().HasData(
                new Teams { Id = 1, TeamName = "Baltimore Ravens", PrimaryColor = "#241773", divisionId = 1, conferenceId = 1 },
                new Teams { Id = 2, TeamName = "Cincinnati Bengals", PrimaryColor = "#FB4F14", divisionId = 1, conferenceId = 1 },
                new Teams { Id = 3, TeamName = "Cleveland Browns", PrimaryColor = "#311D00", divisionId = 1, conferenceId = 1 },
                new Teams { Id = 4, TeamName = "Pittsburgh Steelers", PrimaryColor = "#FFB612", divisionId = 1, conferenceId = 1 },

                new Teams { Id = 5, TeamName = "Buffalo Bills", PrimaryColor = "#00338D", divisionId = 2, conferenceId = 1 },
                new Teams { Id = 6, TeamName = "New England Patriots", PrimaryColor = "#002244", divisionId = 2, conferenceId = 1 },
                new Teams { Id = 7, TeamName = "New York Jets", PrimaryColor = "#125740", divisionId = 2, conferenceId = 1 },
                new Teams { Id = 8, TeamName = "Miami Dolphins", PrimaryColor = "#008E97", divisionId = 2, conferenceId = 1 },

                new Teams { Id = 9, TeamName = "Houston Texans", PrimaryColor = "#03202F", divisionId = 3, conferenceId = 1 },
                new Teams { Id = 10, TeamName = "Jacksonville Jaguars", PrimaryColor = "#006778", divisionId = 3, conferenceId = 1 },
                new Teams { Id = 11, TeamName = "Tennessee Titans", PrimaryColor = "#4B92DB", divisionId = 3, conferenceId = 1 },
                new Teams { Id = 12, TeamName = "Indianapolis Colts", PrimaryColor = "#002C5F", divisionId = 3, conferenceId = 1 },

                new Teams { Id = 13, TeamName = "Denver Broncos", PrimaryColor = "#FB4F14", divisionId = 4, conferenceId = 1 },
                new Teams { Id = 14, TeamName = "Kansas City Chiefs", PrimaryColor = "#E31837", divisionId = 4, conferenceId = 1 },
                new Teams { Id = 15, TeamName = "LA Chargers", PrimaryColor = "#0080C6", divisionId = 4, conferenceId = 1 },
                new Teams { Id = 16, TeamName = "Las Vegas Raiders", PrimaryColor = "#A5ACAF", divisionId = 4, conferenceId = 1 },

                new Teams { Id = 17, TeamName = "Chicago Bears", PrimaryColor = "#0B162A", divisionId = 1, conferenceId = 2 },
                new Teams { Id = 18, TeamName = "Detroit Lions", PrimaryColor = "#0076B6", divisionId = 1, conferenceId = 2 },
                new Teams { Id = 19, TeamName = "Green Bay Packers", PrimaryColor = "#203731", divisionId = 1, conferenceId = 2 },
                new Teams { Id = 20, TeamName = "Minnesota Vikings", PrimaryColor = "#4F2683", divisionId = 1, conferenceId = 2 },

                new Teams { Id = 21, TeamName = "New York Giants", PrimaryColor = "#0B2265", divisionId = 2, conferenceId = 2 },
                new Teams { Id = 22, TeamName = "Philadelphia Eagles", PrimaryColor = "#004C54", divisionId = 2, conferenceId = 2 },
                new Teams { Id = 23, TeamName = "Washington Commanders", PrimaryColor = "#5A1414", divisionId = 2, conferenceId = 2 },
                new Teams { Id = 24, TeamName = "Dallas Cowboys", PrimaryColor = "#003594", divisionId = 2, conferenceId = 2 },

                new Teams { Id = 25, TeamName = "Atlanta Falcons", PrimaryColor = "#A71930", divisionId = 3, conferenceId = 2 },
                new Teams { Id = 26, TeamName = "Carolina Panthers", PrimaryColor = "#0085CA", divisionId = 3, conferenceId = 2 },
                new Teams { Id = 27, TeamName = "New Orleans Saints", PrimaryColor = "#D3BC8D", divisionId = 3, conferenceId = 2 },
                new Teams { Id = 28, TeamName = "Tampa Bay Buccaneers", PrimaryColor = "#D50A0A", divisionId = 3, conferenceId = 2 },

                new Teams { Id = 29, TeamName = "Arizona Cardinals", PrimaryColor = "#97233F", divisionId = 4, conferenceId = 2 },
                new Teams { Id = 30, TeamName = "Los Angeles Rams", PrimaryColor = "#003594", divisionId = 4, conferenceId = 2 },
                new Teams { Id = 31, TeamName = "San Francisco 49ers", PrimaryColor = "#AA0000", divisionId = 4, conferenceId = 2 },
                new Teams { Id = 32, TeamName = "Seattle Seahawks", PrimaryColor = "#69BE28", divisionId = 4, conferenceId = 2 }
                
            );
        }
    }
}
