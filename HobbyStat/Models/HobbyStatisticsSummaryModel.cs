using System.ComponentModel.DataAnnotations;

namespace HobbyStat.Models;

public class HobbyStatisticsSummaryModel
{
    public int HobbyId { get; set; }
    public string HobbyName { get; set; }
    public decimal TotalValue { get; set; }
    public decimal AverageValue { get; set; }
    public int EntriesCount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public double? AverageMoodRating { get; set; }
}