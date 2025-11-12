using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlanIt.Data;
using PlanIt.Models;

namespace PlanIt.Controllers
{
    /// <summary>
    /// Handles all CRUD operations and related actions for Projects.
    /// </summary>
    public class ProjectsController(AppDbContext context) : Controller
    {
        private readonly AppDbContext _context = context;

        /// <summary>
        /// Displays a list of all projects with their creators.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // Retrieves all projects and includes related user data for display.
            var appDbContext = _context.Projects.Include(p => p.CreatedByUser);

            return View(await appDbContext.ToListAsync());
        }

        /// <summary>
        /// Shows detailed information for a specific project.
        /// </summary>
        /// <param name="id">The ID of the project to display.</param>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            // Retrieves a single project record along with its related user entity.
            var project = await _context.Projects
                .Include(p => p.CreatedByUser)
                .FirstOrDefaultAsync(m => m.ProjectId == id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        /// <summary>
        /// Returns the view for creating a new project.
        /// </summary>
        public IActionResult Create()
        {
            // Populates the dropdown list with users for project creation.
            ViewBag.CreatedBy = new SelectList(_context.Users, "UserId", "FullName");

            return View();
        }

        /// <summary>
        /// Creates a new project and saves it to the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProjectId,ProjectName,Description,CreatedBy,StartDate,EndDate,Status")] Project project)
        {
            if (ModelState.IsValid)
            {
                // Adds a new project record to the database context.
                _context.Add(project);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Re-populates dropdown if validation fails.
            ViewData["CreatedBy"] = new SelectList(_context.Users, "UserId", "Email", project.CreatedBy);
            return View(project);
        }

        /// <summary>
        /// Returns the view for editing an existing project.
        /// </summary>
        /// <param name="id">The ID of the project to edit.</param>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            // Retrieves the project to be edited, including its creator.
            var project = await _context.Projects
                .Include(p => p.CreatedByUser)
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (project == null)
                return NotFound();

            // Populates the dropdown for user selection.
            ViewData["CreatedBy"] = new SelectList(_context.Users, "UserId", "Email", project.CreatedBy);

            return View(project);
        }

        /// <summary>
        /// Updates the project details in the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProjectId,ProjectName,Description,StartDate,EndDate,Status")] Project project)
        {
            if (id != project.ProjectId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Retrieves the existing project to preserve CreatedBy field.
                    var existingProject = await _context.Projects.AsNoTracking()
                        .FirstOrDefaultAsync(p => p.ProjectId == id);

                    if (existingProject == null)
                        return NotFound();

                    project.CreatedBy = existingProject.CreatedBy; // Preserve creator info

                    // Updates project in the database.
                    _context.Update(project);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Handles concurrency exceptions if multiple users edit the same record.
                    if (!_context.Projects.Any(e => e.ProjectId == project.ProjectId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(project);
        }

        /// <summary>
        /// Displays the confirmation view for deleting a project.
        /// </summary>
        /// <param name="id">The ID of the project to delete.</param>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            // Finds the project to confirm deletion, including user details.
            var project = await _context.Projects
                .Include(p => p.CreatedByUser)
                .FirstOrDefaultAsync(m => m.ProjectId == id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        /// <summary>
        /// Permanently deletes the selected project from the database.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Finds the project to delete.
            var project = await _context.Projects.FindAsync(id);

            if (project != null)
            {
                _context.Projects.Remove(project);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Redirects to the list of tasks associated with a specific project.
        /// </summary>
        /// <param name="id">The ID of the project whose tasks are being viewed.</param>
        public IActionResult Tasks(int? id)
        {
            if (id == null)
                return NotFound();

            // Redirects to the TasksController Index method with project ID as parameter.
            return RedirectToAction("Index", "Tasks", new { projectId = id });
        }
    }
}
