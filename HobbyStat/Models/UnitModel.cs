using System.ComponentModel.DataAnnotations;

namespace HobbyStat.Models;

public class UnitModel
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Name { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual ICollection<HobbyUnitModel> HobbyUnits { get; set; } = new List<HobbyUnitModel>();
    public virtual ICollection<StatisticEntryModel> StatisticEntries { get; set; } = new List<StatisticEntryModel>();
}