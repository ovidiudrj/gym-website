
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymWebApp.Models;
using GymWebApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Admin")]
public class ClassSessionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClassSessionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CLASSSESSIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ClassSessions.Include( c => c.FitnessClass).ToListAsync());
    }

    // GET: CLASSSESSIONS/Create
    public IActionResult Create()
    {
        //trimitem la GET si clasele de fitness
        ViewData["FitnessClassId"] = new SelectList(_context.FitnessClasses, "Id", "Name");
        return View();
    }

    // POST: CLASSSESSIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FitnessClassId,DayOfWeek,StartTime")] ClassSession classsession)
    {
        if (ModelState.IsValid)
        {
            _context.Add(classsession);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["FitnessClassId"] = new SelectList(_context.FitnessClasses, "Id", "Name", classsession.FitnessClassId);
        return View(classsession);
    }

    // GET: CLASSSESSIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var classsession = await _context.ClassSessions.FindAsync(id);
        if (classsession == null)
        {
            return NotFound();
        }
        ViewData["FitnessClassId"] = new SelectList(_context.FitnessClasses, "Id", "Name", classsession.FitnessClassId);
        return View(classsession);
    }

    // POST: CLASSSESSIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,FitnessClassId,DayOfWeek,StartTime")] ClassSession classsession)
    {
        if (id != classsession.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(classsession);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClassSessionExists(classsession.Id))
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
        ViewData["FitnessClassId"] = new SelectList(_context.FitnessClasses, "Id", "Name", classsession.FitnessClassId);
        return View(classsession);
    }

    // GET: CLASSSESSIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var classsession = await _context.ClassSessions
            .FirstOrDefaultAsync(m => m.Id == id);
        if (classsession == null)
        {
            return NotFound();
        }

        return View(classsession);
    }

    // POST: CLASSSESSIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var classsession = await _context.ClassSessions.FindAsync(id);
        if (classsession != null)
        {
            _context.ClassSessions.Remove(classsession);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ClassSessionExists(int? id)
    {
        return _context.ClassSessions.Any(e => e.Id == id);
    }
}
