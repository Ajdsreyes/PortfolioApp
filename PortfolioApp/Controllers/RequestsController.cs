using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Data;
using PortfolioApp.Models;

namespace PortfolioApp.Controllers
{
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // READ (List all requests)
        public async Task<IActionResult> Index()
        {
            return View(await _context.Requests.ToListAsync());
        }

        // READ (Details)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.Requests.FirstOrDefaultAsync(m => m.Id == id);
            if (request == null) return NotFound();

            return View(request);
        }

        // CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Request request)
        {
            if (ModelState.IsValid)
            {
                request.DateSubmitted = DateTime.Now;
                _context.Add(request);
                await _context.SaveChangesAsync();
                return RedirectToAction("Success", "Home");
            }
            return View(request);
        }

        // UPDATE (Edit page)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.Requests.FindAsync(id);
            if (request == null) return NotFound();

            return View(request);
        }

        // UPDATE (Save edit)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Request request)
        {
            if (id != request.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(request);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        // DELETE (Confirm page)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.Requests.FirstOrDefaultAsync(m => m.Id == id);
            if (request == null) return NotFound();

            return View(request);
        }

        // DELETE (Confirmed)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var request = await _context.Requests.FindAsync(id);
            _context.Requests.Remove(request);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Dashboard()
        {
            var requests = await _context.Requests
                .OrderByDescending(r => r.DateSubmitted)
                .ToListAsync();

            ViewBag.TotalRequests = requests.Count;

            return View(requests);
        }

    }
}
