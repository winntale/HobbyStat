using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HobbyStat.Models;

// this model is for statistics for specific hobby charts
public class StatisticEntryModel
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [ForeignKey(nameof(Hobby))]
    public int HobbyId { get; set; }
    
    [Required]
    public int UnitId { get; set; }
    
    [Required(ErrorMessage = "You must enter a date of recording")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of recording")]
    //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
    public DateTime Date { get; set; }
    
    [Required(ErrorMessage = "A value is required")]
    [Range(0, double.MaxValue, ErrorMessage = "A value must be a positive number")]
    [Display(Name = "Value")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Value { get; set; }
    
    [StringLength(250, ErrorMessage = "A maximum note must not exceed 250 characters")]
    [Display(Name = "Note")]
    public string? Note { get; set; }
    
    [Range(1, 10, ErrorMessage = "A value must be between 1 and 10")]
    [Display(Name = "Mood (1 - 10)")]
    public int? MoodRating { get; set; }
    
    [Display(Name = "Time of creation")]
    public DateTime CreatedAt { get; set; }
    
    [ValidateNever]
    public virtual HobbyModel Hobby { get; set; }
    
    [ValidateNever]
    public virtual UnitModel Unit { get; set; }
}