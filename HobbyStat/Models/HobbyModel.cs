using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HobbyStat.Models;

// that's model for define some of my hobby
public class HobbyModel
{
    [Key]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Name is required")]
    [StringLength(25, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 25 characters")]
    [Display(Name = "Hobby name")]
    public string Name { get; set; }

    [StringLength(250, MinimumLength = 2, ErrorMessage = "Description must be between 2 and 250 characters")]
    [Display(Name = "Hobby description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Color are required")]
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be in #RRGGBB format")]
    [Display(Name = "Graphs color")]
    public string Color { get; set; } = "#3498db";

    [Display(Name = "Date of creation")] 
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    [Display(Name = "Date of last editing")]
    public DateTime? LastEditDate { get; set; }
    
    [Display(Name = "Is active")]
    public bool IsActive { get; set; } = true;

    [ValidateNever]
    public virtual ICollection<StatisticEntryModel> StatisticEntries { get; set; } = new List<StatisticEntryModel>();
    
    [ValidateNever]
    public virtual ICollection<HobbyUnitModel> HobbyUnits { get; set; } = new List<HobbyUnitModel>();
}