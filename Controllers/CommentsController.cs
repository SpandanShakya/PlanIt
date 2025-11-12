using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlanIt.Data;
using PlanIt.Models;

namespace PlanIt.Controllers
{
    /// <summary>
    /// Handles CRUD operations and related actions for Comments.
    /// </summary>
    public class CommentsController : Controller
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentsController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public CommentsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Displays a list of comments. Can be filtered by task ID.
        /// </summary>
        /// <param name="taskId">Optional task ID to filter comments.</param>
        public async Task<IActionResult> Index(int? taskId)
        {
            try
            {
                // Start with all comments including related Task and User.
                var commentsQuery = _context.Comments
                    .Include(c => c.Task)
                    .Include(c => c.User)
                    .AsQueryable();

                // Filter comments by task if taskId is provided.
                if (taskId.HasValue)
                {
                    commentsQuery = commentsQuery.Where(c => c.TaskId == taskId.Value);
                }

                var comments = await commentsQuery.ToListAsync();

                // Pass taskId to the view for UI purposes (e.g., highlighting).
                ViewBag.TaskId = taskId;

                return View(comments);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving comments: {ex.Message}");
                return View(new List<Comment>());
            }
        }

        /// <summary>
        /// Displays details for a specific comment.
        /// </summary>
        /// <param name="id">The ID of the comment to display.</param>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                // Retrieve the comment by ID including related Task and User.
                var comment = await _context.Comments
                    .Include(c => c.Task)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.CommentId == id);

                if (comment == null)
                    return NotFound();

                return View(comment);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving comment details: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Returns the view for creating a new comment.
        /// </summary>
        public IActionResult Create()
        {
            // Populate dropdowns for selecting Task and User.
            ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "Title");
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "FullName");
            return View();
        }

        /// <summary>
        /// Handles comment creation and stores the new record in the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CommentId,Content,CreatedAt,UserId,TaskId,ProjectId")] Comment comment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Track the new comment for insertion.
                    _context.Add(comment);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"An error occurred while creating the comment: {ex.Message}");
                }
            }

            // Repopulate dropdowns if model validation fails.
            ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "Title", comment.TaskId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "FullName", comment.UserId);
            return View(comment);
        }

        /// <summary>
        /// Displays the edit view for an existing comment.
        /// </summary>
        /// <param name="id">The ID of the comment to edit.</param>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                // Retrieve the comment including related Task and User.
                var comment = await _context.Comments
                    .Include(c => c.Task)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.CommentId == id);

                if (comment == null)
                    return NotFound();

                return View(comment);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving comment for edit: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Updates comment information in the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CommentId,Content,CreatedAt,UserId,TaskId,ProjectId")] Comment comment)
        {
            if (id != comment.CommentId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Update the comment record.
                    _context.Update(comment);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CommentExists(comment.CommentId))
                        return NotFound();
                    else
                        throw;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"An error occurred while updating the comment: {ex.Message}");
                    return View(comment);
                }
            }

            // Repopulate dropdowns if validation fails.
            ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "Title", comment.TaskId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "FullName", comment.UserId);
            return View(comment);
        }

        /// <summary>
        /// Displays the confirmation page before deleting a comment.
        /// </summary>
        /// <param name="id">The ID of the comment to delete.</param>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                // Retrieve the comment including related Task and User.
                var comment = await _context.Comments
                    .Include(c => c.Task)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.CommentId == id);

                if (comment == null)
                    return NotFound();

                return View(comment);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving comment for deletion: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Confirms deletion and removes the comment from the database.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Find the comment by ID.
                var comment = await _context.Comments.FindAsync(id);

                // Remove it from the context if found.
                if (comment != null)
                {
                    _context.Comments.Remove(comment);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred while deleting the comment: {ex.Message}");
                return View();
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Checks if a comment exists in the database.
        /// </summary>
        /// <param name="id">The comment ID to check.</param>
        private bool CommentExists(int id)
        {
            return _context.Comments.Any(e => e.CommentId == id);
        }
    }
}
