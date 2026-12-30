using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class ResidenceRoomsController : Controller
{
    private readonly UniversityDbContext _context;

    public ResidenceRoomsController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: RESIDENCEROOMS
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, int? searchResidenceId = null, string? searchNumber = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        PopulateDropdowns(searchResidenceId);

        var rooms = _context.ResidenceRoom
            .Include(r => r.Residence)
            .AsQueryable();

        if (searchResidenceId != null)
        {
            rooms = rooms.Where(r => r.ResidenceId == searchResidenceId);
        }

        if (!string.IsNullOrEmpty(searchNumber))
        {
            rooms = rooms.Where(r => r.Number.Contains(searchNumber));
        }

        var queryOptions = await QueryOptions<ResidenceRoom>.CreateAsync(
            rooms.OrderBy(r => r.Residence!.Name).ThenBy(r => r.Number), page);

        ViewBag.SearchResidenceId = searchResidenceId;
        ViewBag.SearchNumber = searchNumber;

        return View(queryOptions);
    }

    // GET: RESIDENCEROOMS/Details/5
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var room = await _context.ResidenceRoom
            .Include(r => r.Residence)
            .FirstOrDefaultAsync(m => m.ResidenceRoomId == id);

        if (room == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(room);
    }

    // GET: RESIDENCEROOMS/Create
    // The optional residenceId pre-selects the residence (link "Add room" in the residence details).
    [Authorize(Roles = AccommodationRoles.Staff)]
    public IActionResult Create(int? residenceId)
    {
        PopulateDropdowns(residenceId);

        return View(new ResidenceRoom { Number = "", ResidenceId = residenceId ?? 0 });
    }

    // POST: RESIDENCEROOMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Create([Bind("ResidenceRoomId,ResidenceId,Number,Floor,Capacity")] ResidenceRoom room)
    {
        if (await _context.ResidenceRoom.AnyAsync(r => r.ResidenceId == room.ResidenceId && r.Number == room.Number))
        {
            ModelState.AddModelError(nameof(ResidenceRoom.Number), "This residence already has a room with this number.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(room);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The room could not be created. Please try again later. If the problem persists, contact the administrator.");
                PopulateDropdowns(room.ResidenceId);
                return View(room);
            }

            return RedirectToAction(nameof(Details), new { id = room.ResidenceRoomId, successMessage = "Room successfully created." });
        }

        PopulateDropdowns(room.ResidenceId);
        return View(room);
    }

    // GET: RESIDENCEROOMS/Edit/5
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var room = await _context.ResidenceRoom.FindAsync(id);
        if (room == null)
        {
            return View("NotFound");
        }

        PopulateDropdowns(room.ResidenceId);

        return View(room);
    }

    // POST: RESIDENCEROOMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id, [Bind("ResidenceRoomId,ResidenceId,Number,Floor,Capacity")] ResidenceRoom room)
    {
        if (id != room.ResidenceRoomId)
        {
            return NotFound();
        }

        if (await _context.ResidenceRoom.AnyAsync(r => r.ResidenceId == room.ResidenceId && r.Number == room.Number && r.ResidenceRoomId != room.ResidenceRoomId))
        {
            ModelState.AddModelError(nameof(ResidenceRoom.Number), "This residence already has another room with this number.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(room);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoomExists(room.ResidenceRoomId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Details), new { id = room.ResidenceRoomId, successMessage = "Room successfully updated." });
        }

        PopulateDropdowns(room.ResidenceId);
        return View(room);
    }

    // GET: RESIDENCEROOMS/Delete/5
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var room = await _context.ResidenceRoom
            .Include(r => r.Residence)
            .FirstOrDefaultAsync(m => m.ResidenceRoomId == id);

        if (room == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The room was already deleted by another user." });
        }

        return View(room);
    }

    // POST: RESIDENCEROOMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var room = await _context.ResidenceRoom
            .Include(r => r.Residence)
            .FirstOrDefaultAsync(m => m.ResidenceRoomId == id);

        if (room != null)
        {
            try
            {
                _context.ResidenceRoom.Remove(room);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This room is used by allocations. If you wish to delete this room, please remove or change those allocations first.");
                return View(room);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Room deleted successfully." });
    }

    private void PopulateDropdowns(int? residenceId = null)
    {
        ViewBag.ResidenceId = new SelectList(_context.Residence.OrderBy(r => r.Name), "ResidenceId", "Name", residenceId);
    }

    private bool RoomExists(int id)
    {
        return _context.ResidenceRoom.Any(e => e.ResidenceRoomId == id);
    }
}
