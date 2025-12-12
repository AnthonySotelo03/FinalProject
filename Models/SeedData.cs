using Microsoft.EntityFrameworkCore;

namespace FinalProject.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new AppDbContext(serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>());

        if (context.Players.Any())
        {
            return;
        }

        List<Player> players = new List<Player>
        {
            new Player { FullName = "Mike Maignan", Age = 30, Height = "6'3\"", Weight = 194, Nationality = "France", Position = "GK"},
            new Player { FullName = "Pietro Terracciano", Age = 35, Height = "6'4\"", Weight = 185, Nationality = "Italy", Position = "GK"},
            new Player { FullName = "Lorenzo Torriani", Age = 20, Height = "6'6\"", Weight = 192, Nationality = "Italy", Position = "GK"},
            new Player { FullName = "Pervis Estupiñán", Age = 27, Height = "5'9\"", Weight = 161, Nationality = "Ecuador", Position = "LB"},
            new Player { FullName = "Koni De Winter", Age = 23, Height = "6'2\"", Weight = 161, Nationality = "Belgium", Position = "CB"},
            new Player { FullName = "Fikayo Tomori", Age = 27, Height = "6'1\"", Weight = 163, Nationality = "England", Position = "CB"},
            new Player { FullName = "Zachary Athekame", Age = 20, Height = "5'11\"", Weight = 161, Nationality = "Switzerland", Position = "RB"},
            new Player { FullName = "David Odogu", Age = 19, Height = "6'3\"", Weight = 183, Nationality = "Germany", Position = "CB"},
            new Player { FullName = "Strahinja Pavlovic", Age = 24, Height = "6'4\"", Weight = 192, Nationality = "Serbia", Position = "CB"},
            new Player { FullName = "Davide Bartesaghi", Age = 19, Height = "6'4\"", Weight = 190, Nationality = "Italy", Position = "LB"},
            new Player { FullName = "Matteo Gabbia", Age = 26, Height = "6'1\"", Weight = 172, Nationality = "Italy", Position = "CB"},
            new Player { FullName = "Samuele Ricci", Age = 24, Height = "5'11\"", Weight = 168, Nationality = "Italy", Position = "CM"},
            new Player { FullName = "Ruben Loftus-Cheek", Age = 29, Height = "6'3\"", Weight = 192, Nationality = "England", Position = "CM"},
            new Player { FullName = "Christian Pulisic", Age = 27, Height = "5'10\"", Weight = 161, Nationality = "USA", Position = "FW"},
            new Player { FullName = "Adrien Rabiot", Age = 30, Height = "6'2\"", Weight = 159, Nationality = "France", Position = "CM"},
            new Player { FullName = "Luka Modric", Age = 40, Height = "5'8\"", Weight = 146, Nationality = "Croatia", Position = "CM"},
            new Player { FullName = "Youssouf Fofana", Age = 26, Height = "6'1\"", Weight = 163, Nationality = "France", Position = "CM"},
            new Player { FullName = "Ardon Jashari", Age = 23, Height = "5'11\"", Weight = 179, Nationality = "Switzerland", Position = "CM"},
            new Player { FullName = "Santiago Giménez", Age = 24, Height = "6'0\"", Weight = 172, Nationality = "Mexico", Position = "FW"},
            new Player { FullName = "Rafael Leão", Age = 26, Height = "6'2\"", Weight = 179, Nationality = "Portugal", Position = "FW"},
            new Player { FullName = "Christopher Nkunku", Age = 28, Height = "5'10\"", Weight = 196, Nationality = "France", Position = "FW"},
            new Player { FullName = "Alexis Saelemaekers", Age = 26, Height = "5'11\"", Weight = 159, Nationality = "Belgium", Position = "RM"}

        };
        context.AddRange(players);
        context.SaveChanges();

        List<Stats> stats = new List<Stats>
        {
            new Stats { Apperances = 16, Saves = 37, CleanSheets = 5, YellowCards = 1, RedCards = 0, Ratings = 7.34, MarketValue = 17000000 },
            new Stats { Apperances = 2, Saves = 4, CleanSheets = 1, YellowCards = 0, RedCards = 0,Ratings = 7.06, MarketValue = 734000},
            new Stats { Apperances = 0, MarketValue = 556000},
            new Stats { Apperances = 9, Goals = 0, Assists = 1, YellowCards = 1, RedCards = 1,Ratings = 6.8, MarketValue = 23000000},
            new Stats { Apperances = 9, Goals = 0, Assists = 0, YellowCards = 0, RedCards = 0,Ratings = 6.6, MarketValue = 26000000},
            new Stats { Apperances = 15, Goals = 0, Assists = 3, YellowCards = 3, RedCards = 0,Ratings = 7.4, MarketValue = 18000000},
            new Stats { Apperances = 8, Goals = 1, Assists = 0, YellowCards = 2, RedCards = 0,Ratings = 6.7, MarketValue = 11000000},
            new Stats { Apperances = 1, Goals = 0, Assists = 0, YellowCards = 0, RedCards = 0,Ratings = 6.0, MarketValue = 8200000},
            new Stats { Apperances = 17, Goals = 2, Assists = 1, YellowCards = 1, RedCards = 0,Ratings = 7.3, MarketValue = 21000000},
            new Stats { Apperances = 12, Goals = 0, Assists = 1, YellowCards = 1, RedCards = 0,Ratings = 7.0, MarketValue = 3900000},
            new Stats { Apperances = 15, Goals = 0, Assists = 0, YellowCards = 2, RedCards = 0,Ratings = 7.1, MarketValue = 18000000},
            new Stats { Apperances = 14, Goals = 1, Assists = 0, YellowCards = 1, RedCards = 0,Ratings = 7.0, MarketValue = 27000000},
            new Stats { Apperances = 15, Goals = 1, Assists = 0, YellowCards = 0, RedCards = 0,Ratings = 6.8, MarketValue = 8900000},
            new Stats { Apperances = 12, Goals = 9, Assists = 2, YellowCards = 0, RedCards = 0,Ratings = 7.7, MarketValue = 46000000},
            new Stats { Apperances = 9, Goals = 1, Assists = 1, YellowCards = 1, RedCards = 0,Ratings = 7.3, MarketValue = 21000000},
            new Stats { Apperances = 16, Goals = 1, Assists = 2, YellowCards = 2, RedCards = 0,Ratings = 7.6, MarketValue = 2300000},
            new Stats { Apperances = 15, Goals = 1, Assists = 2, YellowCards = 3, RedCards = 0,Ratings = 7.1, MarketValue = 35000000},
            new Stats { Apperances = 3, Goals = 0, Assists = 0, YellowCards = 0, RedCards = 0,Ratings = 6.4, MarketValue = 40000000},
            new Stats { Apperances = 11, Goals = 1, Assists = 1, YellowCards = 1, RedCards = 0,Ratings = 6.8, MarketValue = 26000000},
            new Stats { Apperances = 12, Goals = 6, Assists = 1, YellowCards = 1, RedCards = 0,Ratings = 7.1, MarketValue = 74000000},
            new Stats { Apperances = 12, Goals = 1, Assists = 1, YellowCards = 0, RedCards = 0,Ratings = 6.7, MarketValue = 40000000},
            new Stats { Apperances = 17, Goals = 2, Assists = 3, YellowCards = 1, RedCards = 0,Ratings = 7.7, MarketValue = 20000000}
            
        };
        context.AddRange(stats);
        context.SaveChanges();

        List<PlayerStats> playerStats = new List<PlayerStats>
        {
            new PlayerStats {PlayerID = 1, StatsID = 1},
            new PlayerStats {PlayerID = 2, StatsID = 2},
            new PlayerStats {PlayerID = 3, StatsID = 3},
            new PlayerStats {PlayerID = 4, StatsID = 4},
            new PlayerStats {PlayerID = 5, StatsID = 5},
            new PlayerStats {PlayerID = 6, StatsID = 6},
            new PlayerStats {PlayerID = 7, StatsID = 7},
            new PlayerStats {PlayerID = 8, StatsID = 8},
            new PlayerStats {PlayerID = 9, StatsID = 9},
            new PlayerStats {PlayerID = 10, StatsID = 10},
            new PlayerStats {PlayerID = 11, StatsID = 11},
            new PlayerStats {PlayerID = 12, StatsID = 12},
            new PlayerStats {PlayerID = 13, StatsID = 13},
            new PlayerStats {PlayerID = 14, StatsID = 14},
            new PlayerStats {PlayerID = 15, StatsID = 15},
            new PlayerStats {PlayerID = 16, StatsID = 16},
            new PlayerStats {PlayerID = 17, StatsID = 17},
            new PlayerStats {PlayerID = 18, StatsID = 18},
            new PlayerStats {PlayerID = 19, StatsID = 19},
            new PlayerStats {PlayerID = 20, StatsID = 20},
            new PlayerStats {PlayerID = 21, StatsID = 21},
            new PlayerStats {PlayerID = 22, StatsID = 22}
        };
        context.AddRange(playerStats);
        context.SaveChanges();
    }
}