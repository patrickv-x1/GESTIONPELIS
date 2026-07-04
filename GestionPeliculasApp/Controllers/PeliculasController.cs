using GestionPeliculasApp.Data;
using GestionPeliculasApp.Helpers;
using GestionPeliculasApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionPeliculasApp.Controllers
{
    public class PeliculasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private const int PageSize = 5;

        public PeliculasController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Peliculas
        public async Task<IActionResult> Index(string? searchString, int page = 1)
        {
            var query = _context.Peliculas.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(p => p.Titulo.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }

            query = query.OrderByDescending(p => p.Id);

            var model = await PaginatedList<Pelicula>.CreateAsync(query, page, PageSize);
            return View(model);
        }

        // GET: Peliculas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pelicula = await _context.Peliculas.FirstOrDefaultAsync(m => m.Id == id);
            if (pelicula == null) return NotFound();

            return View(pelicula);
        }

        // GET: Peliculas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Peliculas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pelicula pelicula, IFormFile? ImagenFile)
        {
            if (ModelState.IsValid)
            {
                if (ImagenFile != null && ImagenFile.Length > 0)
                {
                    var uploads = Path.Combine(_env.WebRootPath, "images", "peliculas");
                    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                    var fileName = Guid.NewGuid() + Path.GetExtension(ImagenFile.FileName);
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImagenFile.CopyToAsync(stream);
                    }

                    pelicula.ImagenUrl = $"/images/peliculas/{fileName}";
                }
                else
                {
                    // Imagen por defecto
                    pelicula.ImagenUrl = "/images/peliculas/default.png";
                }

                _context.Add(pelicula);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Película creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(pelicula);
        }

        // GET: Peliculas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pelicula = await _context.Peliculas.FindAsync(id);
            if (pelicula == null) return NotFound();
            return View(pelicula);
        }

        // POST: Peliculas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pelicula pelicula, IFormFile? ImagenFile)
        {
            if (id != pelicula.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (ImagenFile != null && ImagenFile.Length > 0)
                    {
                        var uploads = Path.Combine(_env.WebRootPath, "images", "peliculas");
                        if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                        var fileName = Guid.NewGuid() + Path.GetExtension(ImagenFile.FileName);
                        var filePath = Path.Combine(uploads, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await ImagenFile.CopyToAsync(stream);
                        }

                        // Eliminar imagen antigua si existe y no es la por defecto
                        if (!string.IsNullOrEmpty(pelicula.ImagenUrl) && !pelicula.ImagenUrl.EndsWith("default.png"))
                        {
                            var oldPath = Path.Combine(_env.WebRootPath, pelicula.ImagenUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                            if (System.IO.File.Exists(oldPath))
                            {
                                System.IO.File.Delete(oldPath);
                            }
                        }

                        pelicula.ImagenUrl = $"/images/peliculas/{fileName}";
                    }

                    _context.Update(pelicula);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Película actualizada correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PeliculaExists(pelicula.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(pelicula);
        }

        // GET: Peliculas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pelicula = await _context.Peliculas.FirstOrDefaultAsync(m => m.Id == id);
            if (pelicula == null) return NotFound();

            return View(pelicula);
        }

        // POST: Peliculas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pelicula = await _context.Peliculas.FindAsync(id);
            if (pelicula != null)
            {
                // Eliminar imagen física si no es por defecto
                if (!string.IsNullOrEmpty(pelicula.ImagenUrl) && !pelicula.ImagenUrl.EndsWith("default.png"))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, pelicula.ImagenUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                _context.Peliculas.Remove(pelicula);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Película eliminada correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PeliculaExists(int id)
        {
            return _context.Peliculas.Any(e => e.Id == id);
        }
    }
}
