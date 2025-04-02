using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LockheedMartin.Data;
using LockheedMartin.Models;
using LockheedMartin.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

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

        [AllowAnonymous]
        public IActionResult Catalog()
        {
            var applicationDbContext = _context.Planes
                .Include(p => p.PlaneType)
                .Include(p => p.Images);
            var planeTypes = _context.PlaneTypes.ToList();

            ViewBag.PlaneTypes = planeTypes;

            return View(applicationDbContext.ToList());
        }

        // GET: Planes
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Planes
                .Include(p => p.PlaneType)
                .Include(p => p.Images);
            var planeTypes = _context.PlaneTypes.ToList();

            ViewBag.PlaneTypes = planeTypes;

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Planes/Details
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plane = await _context.Planes
                .Include(p => p.PlaneType)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (plane == null)
            {
                return NotFound();
            }

            return View(plane);
        }

        // GET: Planes/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["PlaneTypeId"] = new SelectList(_context.PlaneTypes, "Id", "Name");
            return View();
        }

        // POST: Planes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(PlaneViewModel viewModel)
        {
            foreach (var file in viewModel.ImageFiles)
            {
                bool isValid = true;

                // Validate file size (max 15 KB)
                if (file.Length > 15 * 1024) // 15 KB = 15 * 1024 bytes
                {
                    isValid = false;
                }

                // Validate file format (only JPG or JPEG)
                var allowedExtensions = new[] { ".jpg", ".jpeg" };
                var fileExtension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    isValid = false;
                }

                // Add a consistent error message
                if (!isValid)
                {
                    ModelState.AddModelError("NewImages", "Файлът трябва да бъде под 15 KB и в JPG или JPEG формат.");
                }
            }

            if (ModelState.IsValid)
            {
                var plane = new Plane
                {
                    Name = viewModel.Name,
                    Specification = viewModel.Specification,
                    IsAvailable = viewModel.IsAvailable,
                    PlaneTypeId = viewModel.PlaneTypeId,
                    Images = new List<PlaneImage>()
                };

                // Handle multiple image uploads
                if (viewModel.ImageFiles != null && viewModel.ImageFiles.Count > 0)
                {
                    foreach (var file in viewModel.ImageFiles)
                    {
                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images/Planes");
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        // Add the image to the plane's images collection
                        plane.Images.Add(new PlaneImage
                        {
                            ImagePath = "/Images/Planes/" + uniqueFileName
                        });
                    }
                }

                _context.Add(plane);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PlaneTypeId"] = new SelectList(_context.PlaneTypes, "Id", "Name", viewModel.PlaneTypeId);
            return View(viewModel);
        }

        // GET: Planes/Edit
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plane = await _context.Planes
                .Include(p => p.Images) // Include related images
                .Include(p => p.PlaneType)
                .FirstOrDefaultAsync(p => p.Id == id);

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
                PlaneType = plane.PlaneType,
                Images = plane.Images,
                ImagesToDelete = new List<int>() // Initialize the list for deletion
            };

            ViewData["PlaneTypeId"] = new SelectList(_context.PlaneTypes, "Id", "Name", plane.PlaneTypeId);

            return View(viewModel);
        }

        // POST: Planes/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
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
                    var plane = await _context.Planes
                        .Include(p => p.Images) // Include related images
                        .FirstOrDefaultAsync(p => p.Id == id);

                    if (plane == null)
                    {
                        return NotFound();
                    }

                    // Update the Plane entity with data from the ViewModel
                    plane.Name = viewModel.Name;
                    plane.Specification = viewModel.Specification;
                    plane.IsAvailable = viewModel.IsAvailable;
                    plane.PlaneTypeId = viewModel.PlaneTypeId;

                    // Handle image deletions
                    if (viewModel.ImagesToDelete != null && viewModel.ImagesToDelete.Any())
                    {
                        foreach (var imageId in viewModel.ImagesToDelete)
                        {
                            var imageToDelete = plane.Images.FirstOrDefault(i => i.Id == imageId);
                            if (imageToDelete != null)
                            {
                                // Delete the image file from wwwroot
                                string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, imageToDelete.ImagePath.TrimStart('/'));
                                if (System.IO.File.Exists(imagePath))
                                {
                                    System.IO.File.Delete(imagePath);
                                }

                                // Remove the image from the database
                                plane.Images.Remove(imageToDelete);
                            }
                        }
                    }

                    // Handle new image uploads
                    if (viewModel.ImageFiles != null && viewModel.ImageFiles.Count > 0)
                    {
                        foreach (var file in viewModel.ImageFiles)
                        {
                            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images/Planes");
                            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }

                            // Add the new image to the plane's images collection
                            plane.Images.Add(new PlaneImage
                            {
                                ImagePath = "/Images/Planes/" + uniqueFileName
                            });
                        }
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
            ViewData["PlaneTypeId"] = new SelectList(_context.PlaneTypes, "Id", "Name", viewModel.PlaneTypeId);

            return View(viewModel);
        }

        // GET: Planes/Delete
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plane = await _context.Planes
                .Include(p => p.Images) // Include related images
                .Include(p => p.PlaneType)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plane == null)
            {
                return NotFound();
            }

            return View(plane);
        }

        // POST: Planes/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var plane = await _context.Planes
                .Include(p => p.Images) // Include related images
                .FirstOrDefaultAsync(p => p.Id == id);

            foreach (var image in plane.Images)
            {
                string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, image.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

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
