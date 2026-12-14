
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymWebApp.Models;
using GymWebApp.Data;
using Microsoft.AspNetCore.Authorization;
using GymWebApp.Services;

[Authorize(Roles = "Admin")]
public class TrainersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ImageService _imageService;

    public TrainersController(ApplicationDbContext context, ImageService imageService)
    {
        _context = context;
        _imageService = imageService;
    }

    // GET: TRAINERS
    [AllowAnonymous]
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Trainers.ToListAsync());
    }

    // GET: TRAINERS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TRAINERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,PhoneNumber,Specialization")] Trainer trainer, IFormFile? photo)
    {
        if (photo != null)
        {
            var error = _imageService.Validate(photo);
            if (error != null)
                ModelState.AddModelError("photo", error);
        }

        if (!ModelState.IsValid)
            return View(trainer);

        if (photo != null)
        {
            var path = await _imageService.SaveAsync(photo, "trainers");
            if (path == null)
            {
                ModelState.AddModelError("photo", "The file is not a valid image.");
                return View(trainer);
            }
            trainer.PhotoPath = path;
        }

        _context.Add(trainer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: TRAINERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null)
        {
            return NotFound();
        }
        return View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,FullName,PhoneNumber,Specialization")] Trainer trainer, IFormFile? photo)
    {
        if (id != trainer.Id)
            return NotFound();

        var existing = await _context.Trainers.FindAsync(id);
        if (existing == null)
            return NotFound();

        if (photo != null)
        {
            var error = _imageService.Validate(photo);
            if (error != null)
                ModelState.AddModelError("photo", error);
        }

        if (!ModelState.IsValid)
        {
            trainer.PhotoPath = existing.PhotoPath;
            return View(trainer);
        }

        if (photo != null)
        {
            var path = await _imageService.SaveAsync(photo, "trainers");
            if (path == null)
            {
                ModelState.AddModelError("photo", "The file is not a valid image.");
                trainer.PhotoPath = existing.PhotoPath;
                return View(trainer);
            }
            _imageService.Delete(existing.PhotoPath);
            existing.PhotoPath = path;
        }

        existing.FullName = trainer.FullName;
        existing.PhoneNumber = trainer.PhoneNumber;
        existing.Specialization = trainer.Specialization;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TrainerExists(trainer.Id))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: TRAINERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainer = await _context.Trainers
            .FirstOrDefaultAsync(m => m.Id == id);
        if (trainer == null)
        {
            return NotFound();
        }

        return View(trainer);
    }

    // POST: TRAINERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer != null)
        {
            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();
            _imageService.Delete(trainer.PhotoPath);
        }

        return RedirectToAction(nameof(Index));
    }

    private bool TrainerExists(int? id)
    {
        return _context.Trainers.Any(e => e.Id == id);
    }
}
