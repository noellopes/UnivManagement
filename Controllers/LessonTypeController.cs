
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;
using UnivManagement.Data;

public class LessonTypeController : Controller
{
    private readonly UniversityDbContext _context;

    public LessonTypeController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: LESSONTYPES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.LessonType.ToListAsync());
    }

    // GET: LESSONTYPES/Details/5
    [HttpGet("LessonType/Details/{LessonTypeId}")]
    public async Task<IActionResult> Details(int? lessontypeid)
    {
        if (lessontypeid == null)
        {
            return NotFound();
        }

        var lessontype = await _context.LessonType
            .FirstOrDefaultAsync(m => m.LessonTypeId == lessontypeid);
        if (lessontype == null)
        {
            return NotFound();
        }

        return View(lessontype);
    }

    // GET: LESSONTYPES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: LESSONTYPES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LessonTypeId,Nome")] LessonType lessontype)
    {
        if (ModelState.IsValid)
        {
            _context.Add(lessontype);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(lessontype);
    }

    // GET: LESSONTYPES/Edit/5
    [HttpGet("LessonType/Edit/{LessonTypeId}")]
    public async Task<IActionResult> Edit(int? lessontypeid)
    {
        if (lessontypeid == null)
        {
            return NotFound();
        }

        var lessontype = await _context.LessonType.FindAsync(lessontypeid);
        if (lessontype == null)
        {
            return NotFound();
        }
        return View(lessontype);
    }

    // POST: LESSONTYPES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? lessontypeid, [Bind("LessonTypeId,Nome")] LessonType lessontype)
    {
        if (lessontypeid != lessontype.LessonTypeId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(lessontype);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LessonTypeExists(lessontype.LessonTypeId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(lessontype);
    }

    // GET: LESSONTYPES/Delete/5
    [HttpGet("LessonType/Delete/{LessonTypeId}")]
    public async Task<IActionResult> Delete(int? lessontypeid)
    {
        if (lessontypeid == null)
        {
            return NotFound();
        }

        var lessontype = await _context.LessonType
            .FirstOrDefaultAsync(m => m.LessonTypeId == lessontypeid);
        if (lessontype == null)
        {
            return NotFound();
        }

        return View(lessontype);
    }

    // POST: LESSONTYPES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? lessontypeid)
    {
        var lessontype = await _context.LessonType.FindAsync(lessontypeid);
        if (lessontype != null)
        {
            _context.LessonType.Remove(lessontype);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool LessonTypeExists(int? lessontypeid)
    {
        return _context.LessonType.Any(e => e.LessonTypeId == lessontypeid);
    }
}
