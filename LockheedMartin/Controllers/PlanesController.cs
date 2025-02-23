using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LockheedMartin.Data;
using LockheedMartin.Models;
using LockheedMartin.Models.ViewModels;

namespace LockheedMartin.Controllers
{
    public class PlanesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PlanesController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Planes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Planes.Include(p => p.PlaneType);
            var planeTypes = _context.PlaneTypes.ToList();

            ViewBag.PlaneTypes = planeTypes;

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Planes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plane = await _context.Planes
                .Include(p => p.PlaneType)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (plane == null)
            {
                return NotFound();
            }

            return View(plane);
        }

        // GET: Planes/Create
        public IActionResult Create()
        {
            ViewData["PlaneTypeId"] = new SelectList(_context.PlaneTypes, "Id", "Name");
            return View();
        }

        // POST: Planes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlaneViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                string uniqueFileName = null;

                // Save the uploaded image to wwwroot/Images
                if (viewModel.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images");
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + viewModel.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.ImageFile.CopyToAsync(fileStream);
                    }
                }

                // Map the ViewModel to the Plane entity
                var plane = new Plane
                {
                    Name = viewModel.Name,
                    Specification = viewModel.Specification,
                    IsAvailable = true, // Default value
                    PlaneTypeId = viewModel.PlaneTypeId,
                    ImagePath = uniqueFileName != null ? "/Images/" + uniqueFileName : null
                };

                _context.Add(plane);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PlaneTypeId"] = new SelectList(_context.PlaneTypes, "Id", "Name", viewModel.PlaneTypeId);
            return View(viewModel);
        }

        // GET: Planes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plane = await _context.Planes.FindAsync(id);
            if (plane == null)
            {
                return NotFound();
            }

            // Map the Plane entity to the PlaneViewModel
            var viewModel = new PlaneViewModel
            {
                Id = plane.Id,
                Name = plane.Name,
                Specification = plane.Specification,
                IsAvailable = plane.IsAvailable,
                PlaneTypeId = plane.PlaneTypeId,
                ImagePath = plane.ImagePath // Pass the existing image path (can be null)
            };

            ViewData["PlaneTypeId"] = new SelectList(_context.PlaneTypes, "Id", "Name");

            return View(viewModel); // Ensure the ViewModel is passed to the view
        }

        // POST: Planes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlaneViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Retrieve the existing Plane entity from the database
                    var plane = await _context.Planes.FindAsync(id);
                    if (plane == null)
                    {
                        return NotFound();
                    }

                    // Update the Plane entity with data from the ViewModel
                    plane.Name = viewModel.Name;
                    plane.Specification = viewModel.Specification;
                    plane.IsAvailable = viewModel.IsAvailable;
                    plane.PlaneTypeId = viewModel.PlaneTypeId;

                    // Handle image upload
                    if (viewModel.ImageFile != null)
                    {
                        // Save the new image
                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images");
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + viewModel.ImageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await viewModel.ImageFile.CopyToAsync(fileStream);
                        }

                        // Delete the old image if it exists
                        if (!string.IsNullOrEmpty(plane.ImagePath))
                        {
                            string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, plane.ImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Update the ImagePath with the new file name
                        plane.ImagePath = "/Images/" + uniqueFileName;
                    }

                    // Save changes to the database
                    _context.Update(plane);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PlaneExists(viewModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Repopulate the dropdown if validation fails
            ViewData["PlaneTypeId"] = new SelectList(_context.PlaneTypes, "PlaneTypeId", "Name", viewModel.PlaneTypeId);

            return View(viewModel);
        }

        // GET: Planes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plane = await _context.Planes
                .Include(p => p.PlaneType)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (plane == null)
            {
                return NotFound();
            }

            return View(plane);
        }

        // POST: Planes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var plane = await _context.Planes.FindAsync(id);
            if (plane != null)
            {
                _context.Planes.Remove(plane);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PlaneExists(int id)
        {
            return _context.Planes.Any(e => e.Id == id);
        }
    }
}
