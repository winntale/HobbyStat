using System.Runtime.InteropServices.JavaScript;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HobbyStat.Models;
using HobbyStat.Data;

namespace HobbyStat.Controllers;

public class StatisticsController(ApplicationDbContext context, ILogger<StatisticsController> logger)
    : Controller
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<StatisticsController> _logger = logger;
    
    
    // get statistics query
    public async Task<IActionResult> Index(int[]? hobbyIds, int? unitId, DateTime? startDate, DateTime? endDate)
    {
        try
        {
            var query = _context.StatisticEntries
                .Include(s => s.Hobby)
                .Include(s => s.Unit)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.Date >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(s => s.Date <= endDate.Value);

            if (hobbyIds != null && hobbyIds.Length > 0 && !hobbyIds.Contains(0))
                query = query.Where(s => hobbyIds.Contains(s.HobbyId));
            else
                query = query.Where(s => s.Hobby.IsActive);

            if (unitId.HasValue && unitId.Value > 0)
                query = query.Where(s => s.UnitId == unitId.Value);

            var statistics = await query.OrderByDescending(e => e.Date).ToListAsync();

            ViewBag.HobbyIds = new MultiSelectList(
                await _context.Hobbies.Where(h => h.IsActive).ToListAsync(),
                "Id", "Name", hobbyIds);

            ViewBag.UnitId = new SelectList(
                await _context.Units.OrderBy(u => u.Name).ToListAsync(),
                "Id", "Name", unitId);

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving statistics");
            return View("Error");
        }
    }
    
    // get: create statistics
    public async Task<IActionResult> Create(int? hobbyId)
    {
        ViewBag.HobbyId = new SelectList(
            await _context.Hobbies
                .Where(h => h.IsActive)
                .ToListAsync(), "Id", "Name", hobbyId
        );

        ViewBag.UnitId = new SelectList(
            await _context.Units.OrderBy(u => u.Name).ToListAsync(), "Id", "Name");

        var model = new StatisticEntryModel
        {
            Date = DateTime.Today,
            HobbyId = hobbyId ?? 0
        };

        return View(model);
    }

    // post: create statistics
    [HttpPost, ActionName("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("HobbyId,Date,Value,Note,MoodRating")] StatisticEntryModel statisticEntryModel)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var hobby = await _context.Hobbies.FindAsync(statisticEntryModel.HobbyId);

                if (hobby == null || !hobby.IsActive)
                {
                    ModelState.AddModelError("HobbyId", "Selected hobby is not available.");

                    ViewBag.HobbyId = new SelectList(
                        await _context.Hobbies.Where(h => h.IsActive).ToListAsync(),
                        "Id", "Name", statisticEntryModel.HobbyId
                    );
                    return View(statisticEntryModel);
                }
                
                statisticEntryModel.CreatedAt = DateTime.Now;
                statisticEntryModel.Hobby = hobby;
                
                _context.Add(statisticEntryModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating statistic entry");
                ModelState.AddModelError("", "Error creating statistic entry");
            }
        }
        else
        {
            foreach (var entry in ModelState)
            {
                foreach (var error in entry.Value.Errors)
                {
                    _logger.LogWarning("ModelState error for {FieldId}: {0}", entry.Key, error.ErrorMessage);
                }
            }
        }

        ViewBag.HobbyId = new SelectList(
            await _context.Hobbies
                .Where(h => h.IsActive)
                .ToListAsync(), "Id", "Name", statisticEntryModel.HobbyId
        );

        return View(statisticEntryModel);
    }

    // get edit statistics
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        
        var statisticEntryModel = await _context.StatisticEntries.FindAsync(id);

        if (statisticEntryModel == null)
        {
            return NotFound();
        }

        ViewBag.HobbyId = new SelectList(
            await _context.Hobbies
                .Where(h => h.IsActive)
                .ToListAsync(), "Id", "Name", statisticEntryModel.HobbyId
        );
        
        return View(statisticEntryModel);
    }

    // post edit statistics
    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,HobbyId,Date,Value,Note,MoodRating")] StatisticEntryModel statisticEntryModel)
    {
        if (id != statisticEntryModel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(statisticEntryModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StatisticEntryExists(statisticEntryModel.Id))
                {
                    return NotFound();
                }

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating statistic entry");
                ModelState.AddModelError("", "Error updating statistic entry");
            }
        }

        ViewBag.HobbyId = new SelectList(
            await _context.Hobbies
                .Where(h => h.IsActive)
                .ToListAsync(), "Id", "Name", statisticEntryModel.HobbyId
        );
        
        return View(statisticEntryModel);
    }

    [HttpGet]
    public async Task<IActionResult> GetHobbies()
    {
        try
        {
            var hobbies = await _context.Hobbies
                .Where(h => h.IsActive)
                .Select(h => new { id = h.Id, name = h.Name })
                .ToListAsync();

            return Json(hobbies);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving hobbies");
            return Json(new { success = false, message = "Error retrieving hobbies" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetUnits()
    {
        try
        {
            var units = await _context.Units
                .OrderBy(u => u.Name)
                .Select(u => new { id = u.Id, name = u.Name })
                .ToListAsync();

            return Json(units);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving units");
            return Json(new { success = false, message = "Error retrieving units" });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAjax(int id,
        [Bind("Id,HobbyId,Date,Value,Note,MoodRating,UnitId")] StatisticEntryModel statisticEntryModel)
    {
        if (id != statisticEntryModel.Id)
        {
            return Json(new { success = false, message = "Invalid entry ID" });
        }

        if (ModelState.IsValid)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorsValidating = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return Json(new { success = false, message = "Validation errors", errors = errorsValidating });
                }

                var existingEntry = await _context.StatisticEntries
                    .Include(s => s.Hobby)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (existingEntry == null)
                {
                    return Json(new { success = false, message = "Entry not found" });
                }

                var hobby = await _context.Hobbies
                    .Include(h => h.HobbyUnits)
                    .ThenInclude(hu => hu.Unit)
                    .FirstOrDefaultAsync(h => h.Id == statisticEntryModel.HobbyId);

                if (hobby == null || !hobby.IsActive)
                {
                    return Json(new { success = false, message = "Selected hobby is not available" });
                }

                existingEntry.HobbyId = statisticEntryModel.HobbyId;
                existingEntry.Date = statisticEntryModel.Date;
                existingEntry.Value = statisticEntryModel.Value;
                existingEntry.Note = statisticEntryModel.Note;
                
                if (statisticEntryModel.UnitId > 0)
                {
                    var isValidUnit = hobby.HobbyUnits.Any(hu => hu.UnitId == statisticEntryModel.UnitId);
                    if (isValidUnit)
                    {
                        existingEntry.UnitId = statisticEntryModel.UnitId;
                    }
                }

                _context.Update(existingEntry);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Entry updated successfully" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StatisticEntryExists(statisticEntryModel.Id))
                {
                    return Json(new { success = false, message = "Entry not found" });
                }

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating statistic entry");
                return Json(new { success = false, message = "Error updating entry" });
            }
        }

        var errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        return Json(new { success = false, message = "Validation errors", errors = errors });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var statisticEntryModel = await _context.StatisticEntries.FindAsync(id);
            if (statisticEntryModel == null) return RedirectToAction(nameof(Index));
            _context.StatisticEntries.Remove(statisticEntryModel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting statistic entry");
            return Json(new {success = false, message = "Error deleting statistic entry"});
        }
    }
    
    [HttpGet]
    public async Task<IActionResult> GetNormalizedChartData(
        int[]? hobbyIds, 
        int? unitId,
        DateTime? startDate, 
        DateTime? endDate, 
        int days = 30)
    {
        var endDateValue = endDate ?? DateTime.Today;
        var startDateValue = startDate ?? DateTime.Today.AddDays(-days);

        var query = _context.StatisticEntries
            .Include(e => e.Hobby)
            .Include(e => e.Unit)
            .Where(e => e.Date >= startDateValue && e.Date <= endDateValue);

        if (hobbyIds != null && hobbyIds.Length > 0)
            query = query.Where(e => hobbyIds.Contains(e.HobbyId));
        else
            query = query.Where(e => e.Hobby.IsActive);

        if (unitId.HasValue && unitId.Value > 0)
            query = query.Where(e => e.UnitId == unitId.Value);

        var grouped = await query
            .GroupBy(e => e.HobbyId)
            .Select(g => new
            {
                HobbyId    = g.Key,
                HobbyName  = g.First().Hobby.Name,
                HobbyColor = g.First().Hobby.Color,
                HobbyUnit  = g.First().Unit.Name,
                Data = g.OrderBy(e => e.Date)
                        .Select(e => new
                        {
                            date            = e.Date.ToString("yyyy-MM-dd"),
                            originalValue   = e.Value,
                            normalizedValue = 0.0,
                            mood            = e.MoodRating
                        }).ToList()
            })
            .ToListAsync();

        var result = grouped.Select(h =>
        {
            var values = h.Data.Select(d => d.originalValue).ToList();
            
            // PROBABLY NEED TO ADD SOME LOGIC OVER THIS VALUE
            var min = 0;
            
            var max = values.Max();
            var range = max - min;
            return new
            {
                hobbyId         = h.HobbyId,
                hobbyName       = h.HobbyName,
                hobbyColor      = h.HobbyColor,
                hobbyUnit       = h.HobbyUnit,
                data = h.Data.Select((d, i) => new
                {
                    date            = d.date,
                    originalValue   = d.originalValue,
                    normalizedValue = range > 0 ? (double)(d.originalValue - min) / (double)range : 0.0,
                    mood            = d.mood
                }).ToList()
            };
        });

        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetChartData(
        int[]? hobbyIds,
        int? unitId,
        DateTime? startDate,
        DateTime? endDate,
        int days = 30
    )
    {
        try
        {
            var endDateValue = endDate ?? DateTime.Today;
            var startDateValue = startDate ?? DateTime.Today.AddDays(-days);

            var query = _context.StatisticEntries
                .Include(e => e.Hobby)
                .Include(e => e.Unit)
                .Where(e => e.Date >= startDateValue && e.Date <= endDateValue);

            if (hobbyIds != null && hobbyIds.Length > 0)
                query = query.Where(e => hobbyIds.Contains(e.HobbyId));
            else
                query = query.Where(e => e.Hobby.IsActive);

            if (unitId.HasValue && unitId.Value > 0)
                query = query.Where(e => e.UnitId == unitId.Value);

            var grouped = await query
                .GroupBy(e => e.HobbyId)
                .Select(g => new
                {
                    HobbyId = g.Key,
                    HobbyName = g.First().Hobby.Name,
                    HobbyColor = g.First().Hobby.Color,
                    HobbyUnit = g.First().Unit.Name,
                    Data = g.OrderBy(e => e.Date)
                        .Select(e => new
                        {
                            date = e.Date.ToString("yyyy-MM-dd"),
                            value = e.Value,
                            mood = e.MoodRating
                        }).ToList()
                })
                .ToListAsync();

            var data = grouped.Select(h => new
            {
                hobbyId = h.HobbyId,
                hobbyName = h.HobbyName,
                hobbyColor = h.HobbyColor,
                hobbyUnit = h.HobbyUnit,
                data = h.Data
            });

            return Json(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving chart data");
            return Json(new {success = false, message = "Error retrieving chart data"});
        }
    }
    
    private bool StatisticEntryExists(int id)
    {
        return _context.StatisticEntries.Any(e => e.Id == id);
    }
}