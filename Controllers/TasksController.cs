using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlanIt.Data;
using Task = PlanIt.Models.Task;

namespace PlanIt.Controllers
{
    /// <summary>
    /// Handles CRUD operations and related actions for Tasks.
    /// </summary>
    public class TasksController(AppDbContext context) : Controller
    {
        private readonly AppDbContext _context = context;

        /// <summary>
        /// Displays a list of all tasks. Can be filtered by project ID.
        /// </summary>
        /// <param name="projectId">Optional parameter to filter tasks by project.</param>
        public async Task<IActionResult> Index(int? projectId)
        {
            // Start with all tasks, including related User and Project entities.
            var tasksQuery = _context.Tasks
                .Include(t => t.AssignedUser)
                .Include(t => t.Project)
                .AsQueryable();

            // If projectId is provided, filter tasks for that specific project.
            if (projectId.HasValue)
            {
                tasksQuery = tasksQuery.Where(t => t.ProjectId == projectId.Value);
            }

            // Populate project dropdown for filtering
            ViewBag.Projects = await _context.Projects
                .Select(p => new SelectListItem
                {
                    Value = p.ProjectId.ToString(),
                    Text = p.ProjectName
                })
                .ToListAsync();

            // Store selected project for UI highlighting.
            ViewBag.SelectedProjectId = projectId;

            return View(await tasksQuery.ToListAsync());
        }

        /// <summary>
        /// Displays details for a specific task.
        /// </summary>
        /// <param name="id">The ID of the task to display.</param>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            // Retrieve the task with related user and project info.
            var task = await _context.Tasks
                .Include(t => t.AssignedUser)
                .Include(t => t.Project)
                .FirstOrDefaultAsync(m => m.TaskId == id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        /// <summary>
        /// Returns the view for creating a new task.
        /// </summary>
        public IActionResult Create()
        {
            // Dropdown list for selecting a project.
            ViewBag.ProjectId = new SelectList(_context.Projects, "ProjectId", "ProjectName");

            // Dropdown list for selecting a user.
            ViewBag.AssignedToNames = new SelectList(
                _context.Users.Select(u => new { u.UserId, u.FullName }),
                "UserId",
                "FullName"
            );

            return View();
        }

        /// <summary>
        /// Handles task creation and stores the new record in the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TaskId,Title,Description,ProjectId,AssignedTo,Priority,Status,DueDate,CreatedAt")] Task task)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Add and save new task.
                    _context.Add(task);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Log or handle unexpected errors.
                    ModelState.AddModelError("", $"An error occurred while creating the task: {ex.Message}");
                }
            }

            // Repopulate dropdowns if validation fails or error occurs.
            ViewData["AssignedTo"] = new SelectList(_context.Users, "UserId", "FullName", task.AssignedTo);
            return View(task);
        }

        /// <summary>
        /// Displays the edit view for an existing task.
        /// </summary>
        /// <param name="id">The ID of the task to edit.</param>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            // Retrieve the task to edit with related entities.
            var task = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedUser)
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (task == null)
                return NotFound();

            // Populate dropdowns for editing.
            ViewData["AssignedTo"] = new SelectList(_context.Users, "UserId", "FullName", task.AssignedTo);
            return View(task);
        }

        /// <summary>
        /// Updates task information in the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TaskId,Title,Description,ProjectId,AssignedTo,Priority,Status,DueDate,CreatedAt")] Task task)
        {
            if (id != task.TaskId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Update task and save changes.
                    _context.Update(task);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Handle concurrency issues (e.g., record updated elsewhere).
                    if (!TaskExists(task.TaskId))
                        return NotFound();
                    else
                        throw;
                }
                catch (Exception ex)
                {
                    // Handle unexpected save errors.
                    ModelState.AddModelError("", $"An error occurred while updating the task: {ex.Message}");
                    return View(task);
                }

                return RedirectToAction(nameof(Index));
            }

            // Repopulate dropdowns if validation fails.
            ViewData["AssignedTo"] = new SelectList(_context.Users, "UserId", "FullName", task.AssignedTo);
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectName", task.ProjectId);
            return View(task);
        }

        /// <summary>
        /// Displays the confirmation page before deleting a task.
        /// </summary>
        /// <param name="id">The ID of the task to delete.</param>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            // Retrieve the task with its related entities for confirmation.
            var task = await _context.Tasks
                .Include(t => t.AssignedUser)
                .Include(t => t.Project)
                .FirstOrDefaultAsync(m => m.TaskId == id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        /// <summary>
        /// Confirms deletion and removes the task from the database.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Find and delete the specified task.
                var task = await _context.Tasks.FindAsync(id);
                if (task != null)
                {
                    _context.Tasks.Remove(task);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Display an error message if deletion fails.
                ModelState.AddModelError("", $"An error occurred while deleting the task: {ex.Message}");
                return View();
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Checks if a task exists in the database.
        /// </summary>
        /// <param name="id">The task ID to check.</param>
        private bool TaskExists(int id)
        {
            return _context.Tasks.Any(e => e.TaskId == id);
        }
    }
}
