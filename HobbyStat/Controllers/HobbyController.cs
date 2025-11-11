using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HobbyStat.Models;
using HobbyStat.Data;
using HobbyStat.ViewModels;

namespace HobbyStat.Controllers;

public class HobbyController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HobbyController> _logger;

    public HobbyController(ApplicationDbContext context, ILogger<HobbyController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // get all hobbies
    public async Task<IActionResult> Index()
    {
        try
        {
            var hobbies = await _context.Hobbies
                .Include(h => h.HobbyUnits)
                .ThenInclude(h => h.Unit)
                .Where(h => h.IsActive)
                .OrderByDescending(h => h.CreatedDate)
                .ToListAsync();

            return View(hobbies);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving hobbies");
            return View("Error");
        }
    }

    // get details of specific hobby
    public async Task<IActionResult> Details(int id)
    {
        var hobby = await _context.Hobbies
            .Include(h => h.StatisticEntries)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hobby == null) return NotFound();
        
        return PartialView("_HobbyDetailsPartial", hobby);
    }
    
    
    // get: create hobby request
    public IActionResult Create()
    {
        return View();
    }
    
    // post: create hobby request
    [HttpPost, ActionName("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HobbyCreateEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.AvailableUnits = await _context.Units.Select(u => u.Name).ToListAsync();
            return View(vm);
        }

        var hobby = new HobbyModel
        {
            Name = vm.Name,
            Description = vm.Description,
            Color = vm.Color,
            IsActive = vm.IsActive,
            CreatedDate = DateTime.Now
        };
        _context.Hobbies.Add(hobby);
        await _context.SaveChangesAsync();

        await ProcessUnitsForHobby(hobby.Id, vm.UnitsInput);
        return RedirectToAction(nameof(Index));
    }
    
    // get: hobby edit request
    public async Task<IActionResult> Edit(int? id)
    {
        var hobby = await _context.Hobbies
            .Include(h => h.HobbyUnits).ThenInclude(hu => hu.Unit)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hobby == null) return NotFound();

        ViewBag.AvailableUnits = await _context.Units.Select(u => u.Name).ToListAsync();
        var vm = new HobbyCreateEditViewModel
        {
            Id = hobby.Id,
            Name = hobby.Name,
            Description = hobby.Description,
            UnitsInput = string.Join(", ", hobby.HobbyUnits.Select(hu => hu.Unit.Name)),
            Color = hobby.Color,
            IsActive = hobby.IsActive,
            CreatedDate = hobby.CreatedDate,
            LastEditDate = hobby.LastEditDate
        };
        return View(vm);
    }

    // post: hobby edit request
    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(HobbyCreateEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.AvailableUnits = await _context.Units.Select(u => u.Name).ToListAsync();
            return View(vm);
        }

        var hobby = await _context.Hobbies.FindAsync(vm.Id);
        if (hobby == null) return NotFound();

            
        hobby.Name = vm.Name;
        hobby.Description = vm.Description;
        hobby.Color = vm.Color;
        hobby.IsActive = vm.IsActive;
        hobby.LastEditDate = DateTime.Now;
        await _context.SaveChangesAsync();
        
        await ProcessUnitsForHobby(hobby.Id, vm.UnitsInput);
        return RedirectToAction(nameof(Index));
    }

    private async Task ProcessUnitsForHobby(int hobbyId, string unitsInput)
    {
        var unitNames = unitsInput
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(u => u.Trim())
            .Where(u => u.Length > 0)
            .Distinct()
            .ToList();

        var existing = _context.HobbyUnits.Where(hu => hu.HobbyId == hobbyId);
        _context.HobbyUnits.RemoveRange(existing);

        foreach (var name in unitNames)
        {
            var unit = await _context.Units.FirstOrDefaultAsync(u => u.Name == name)
                       ?? new UnitModel { Name = name, CreatedAt = DateTime.Now };
            if (unit.Id == 0) _context.Units.Add(unit);
            await _context.SaveChangesAsync();

            _context.HobbyUnits.Add(new HobbyUnitModel
            {
                HobbyId = hobbyId,
                UnitId = unit.Id
            });
        }

        await _context.SaveChangesAsync();
    }

    // get: hobby delete request
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hobby = await _context.Hobbies
            .FirstOrDefaultAsync(m => m.Id == id);

        if (hobby == null)
        {
            return NotFound();
        }

        return View(hobby);
    }
    
    // post: soft delete hobby request
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var hobby = await _context.Hobbies.FindAsync(id);

            if (hobby == null) return RedirectToAction(nameof(Index));
            hobby.IsActive = false;
            _context.Update(hobby);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting hobby");
            return View("Error");
        }
    }
    
    private bool HobbyExists(int id)
    {
        return _context.Hobbies.Any(e => e.Id == id);
    }
}