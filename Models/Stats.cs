using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class Stats
{
    public int StatsID {get; set;} // Primary Key
    
    public int Apperances {get; set;}

    public int Goals {get; set;}

    public int Assists {get; set;}  
    
    public int CleanSheets {get; set;}

    public double Ratings {get; set;}

    public int MarketValue {get; set;}

    public int Saves {get; set;}

    public int YellowCards {get; set;}

    public int RedCards {get; set;}

    public List<PlayerStats>? PlayerStats {get; set;} = default!;
}

public class PlayerStats
{
    public int PlayerID {get; set;} //Composite Primary Key, Foreign Key 1
    public int StatsID {get; set;} //Composite Primary Key, Foreign Key 2
    public Player Players {get; set;} = default!;
    public Stats Stats {get; set;} = default!;
}
