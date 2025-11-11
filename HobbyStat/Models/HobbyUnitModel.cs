using System.ComponentModel.DataAnnotations;

namespace HobbyStat.Models;

public class HobbyUnitModel
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int HobbyId { get; set; }
    
    [Required]
    public int UnitId { get; set; }
    
    public virtual HobbyModel Hobby { get; set; }
    public virtual UnitModel Unit { get; set; }
}