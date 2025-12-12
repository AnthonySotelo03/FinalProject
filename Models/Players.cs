using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class Player
{
    public int PlayerID {get; set;} // Primary Key

    [Display(Name = "Full Name")]
    public string FullName {get; set;} = string.Empty;

    public int Age {get; set;}

    [Display (Name = "Ht(ft-in)")]
    public string Height {get; set;} = string.Empty;

    [Display (Name = "Wt(lbs)")]
    public int Weight {get; set;}

    public string Nationality {get; set;} = string.Empty;

    [StringLength(2)]
    public string Position {get; set;} = string.Empty; 

    public string ImageUrl {get; set;} = string.Empty;

    public List<PlayerStats>? PlayerStats {get; set;} = default!;
}
