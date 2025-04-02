using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LockheedMartin.Data;
using LockheedMartin.Models;
using System.Numerics;
using LockheedMartin.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace LockheedMartin.Controllers
{
    public class InquiriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InquiriesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Inquiries
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Inquiries.Include(i => i.Plane);

            // Get unique countries for filters
            var countries = _context.Inquiries
                .Select(i => i.Country)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            // Get unique plane names for filters
            var planeNames = _context.Inquiries
                .Where(i => i.Plane != null) // Ensure Plane is not null
                .Select(i => i.Plane.Name)
                .Distinct()
                .OrderBy(name => name)
                .ToList();

            // Pass data to the view
            ViewBag.Countries = countries;
            ViewBag.PlaneNames = planeNames;

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Inquiries/Details/5
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inquiry = await _context.Inquiries
                .Include(i => i.Plane)
                .Include(i => i.StatusHistories)
                .ThenInclude(u => u.ChangedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inquiry == null)
            {
                return NotFound();
            }

            return View(inquiry);
        }

        // GET: Inquiries/Create
        public IActionResult Create(int? planeId)
        {
            if (planeId.HasValue)
            {
                var plane = _context.Planes.Include(p => p.PlaneType).FirstOrDefault(p => p.Id == planeId);
                ViewData["SelectedPlaneId"] = plane.Id;
                ViewData["SelectedPlaneName"] = plane.Name;
                ViewData["SelectedPlaneType"] = plane.PlaneType.Name;
            }
            else
            {
                ViewData["PlaneId"] = new SelectList(_context.Planes, "Id", "Name");
                ViewData["SelectedPlaneId"] = null;
                ViewData["SelectedPlaneName"] = null;
            }
            return View();
        }

        // POST: Inquiries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inquiry inquiry)
        {
            if (ModelState.IsValid)
            {
                _context.Add(inquiry);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            ViewData["PlaneId"] = new SelectList(_context.Planes, "Id", "Name", inquiry.PlaneId);
            return View();
        }

        // GET: Inquiries/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inquiry = await _context.Inquiries.FindAsync(id);
            if (inquiry == null)
            {
                return NotFound();
            }
            ViewData["PlaneId"] = new SelectList(_context.Planes, "Id", "Name", inquiry.PlaneId);
            return View(inquiry);
        }

        // POST: Inquiries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Subject,Content,Email,FirmName,UIC,Custodian,Country,City,Address,Status,PlaneId")] Inquiry inquiry)
        {
            if (id != inquiry.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inquiry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InquiryExists(inquiry.Id))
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
            ViewData["PlaneId"] = new SelectList(_context.Planes, "Id", "Name", inquiry.PlaneId);
            return View(inquiry);
        }

        // GET: Inquiries/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inquiry = await _context.Inquiries
                .Include(i => i.Plane)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inquiry == null)
            {
                return NotFound();
            }

            return View(inquiry);
        }

        // POST: Inquiries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inquiry = await _context.Inquiries.FindAsync(id);
            if (inquiry != null)
            {
                _context.Inquiries.Remove(inquiry);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int inquiryId, InquiryStatus newStatus)
        {
            var inquiry = await _context.Inquiries.Include(i => i.StatusHistories).FirstOrDefaultAsync(i => i.Id == inquiryId);

            if (inquiry == null)
            {
                return NotFound();
            }

            // Validate the status transition
            if (!IsValidStatusTransition(inquiry.Status, newStatus))
            {
                ModelState.AddModelError(string.Empty, "Invalid status transition.");
                return RedirectToAction("Details", new { id = inquiryId });
            }

            // Update the current status
            inquiry.Status = newStatus;
            var currentUser = await _userManager.GetUserAsync(User);

            // Log the status change
            var statusHistory = new InquiryStatusHistory
            {
                NewStatus = newStatus,
                ChangedAt = DateTime.UtcNow,
                ChangedBy = currentUser, // Get the current user's ID
                Inquiry = inquiry,
                InquiryId = inquiryId
            };

            _context.StatusHistories.Add(statusHistory);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = inquiryId });
        }

        private bool IsValidStatusTransition(InquiryStatus currentStatus, InquiryStatus newStatus)
        {
            // Define valid transitions
            switch (currentStatus)
            {
                case InquiryStatus.Pending:
                    return newStatus == InquiryStatus.InProgress;
                case InquiryStatus.InProgress:
                    return newStatus == InquiryStatus.Completed;
                case InquiryStatus.Completed:
                    return false; // Cannot change status after completion
                default:
                    return false;
            }
        }

        private bool InquiryExists(int id)
        {
            return _context.Inquiries.Any(e => e.Id == id);
        }
    }
}
