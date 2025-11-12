using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlanIt.Data;
using PlanIt.Models;

namespace PlanIt.Controllers
{
    /// <summary>
    /// Handles CRUD operations and file uploads for Attachments.
    /// </summary>
    public class AttachmentsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AttachmentsController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        /// <summary>
        /// Displays a list of all attachments.
        /// </summary>
        public async Task<IActionResult> Index(int? taskId)
        {
            try
            {
                var attachmentsQuery = _context.Attachments.Include(a => a.Task).AsQueryable();

                if (taskId.HasValue)
                {
                    attachmentsQuery = attachmentsQuery.Where(a => a.TaskId == taskId.Value);

                    // Store for view if needed.
                    ViewBag.TaskId = taskId.Value; 
                }

                var attachments = await attachmentsQuery.ToListAsync();
                return View(attachments);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving attachments: {ex.Message}");
                return View(new List<Attachment>());
            }
        }


        /// <summary>
        /// Displays details for a specific attachment.
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                // Retrieve the attachment including its related Task from the database.
                var attachment = await _context.Attachments
                    .Include(a => a.Task)                             // Include Task navigation property
                    .FirstOrDefaultAsync(a => a.AttachmentId == id);  // Filter by attachment ID

                if (attachment == null) return NotFound();

                return View(attachment);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving attachment details: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Returns the view for creating a new attachment.
        /// </summary>
        public IActionResult Create()
        {
            // Populate dropdown for selecting Task.
            ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "Title");
            return View();
        }

        /// <summary>
        /// Handles file upload and attachment creation while preserving original file names.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int TaskId, IFormFile UploadedFile)
        {
            if (UploadedFile == null || UploadedFile.Length == 0)
            {
                ModelState.AddModelError("", "Please select a file to upload.");
                ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "Title", TaskId);
                return View();
            }

            try
            {
                // Determine folder to store uploaded files.
                var attachmentsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/attachments");

                // Ensure the folder exists; create it if not.
                if (!Directory.Exists(attachmentsFolder))
                {
                    Directory.CreateDirectory(attachmentsFolder);
                }

                // Preserve original file name and avoid overwriting existing files.
                var originalFileName = Path.GetFileName(UploadedFile.FileName);
                var fileName = originalFileName;
                var filePath = Path.Combine(attachmentsFolder, fileName);
                int counter = 1;

                while (System.IO.File.Exists(filePath))
                {
                    var nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
                    var ext = Path.GetExtension(originalFileName);
                    fileName = $"{nameWithoutExt}({counter}){ext}";
                    filePath = Path.Combine(attachmentsFolder, fileName);
                    counter++;
                }

                // Save the uploaded file to disk
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await UploadedFile.CopyToAsync(stream);
                }

                // Create a new Attachment record
                var attachment = new Attachment
                {
                    TaskId = TaskId,
                    FileName = originalFileName,        // Display original name
                    FilePath = "/attachments/" + fileName, // Saved file path
                    UploadedAt = DateTime.Now
                };

                _context.Add(attachment);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred while uploading the file: {ex.Message}");
                ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "Title", TaskId);
                return View();
            }
        }

        /// <summary>
        /// Displays the edit view for an existing attachment.
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                // Retrieve the attachment from database to edit.
                var attachment = await _context.Attachments
                    .FirstOrDefaultAsync(a => a.AttachmentId == id); // Filter by attachment ID

                if (attachment == null) return NotFound();

                // Populate Task dropdown for editing.
                ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "Title", attachment.TaskId);
                return View(attachment);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving attachment for edit: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Updates an attachment record in the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AttachmentId,TaskId,FileName,FilePath,UploadedAt")] Attachment attachment)
        {
            if (id != attachment.AttachmentId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                // Re-populate the Task dropdown in case of validation errors
                ViewData["TaskId"] = new SelectList(_context.Tasks, "TaskId", "Title", attachment.TaskId);
                return View(attachment);
            }

            try
            {
                // Retrieve the existing attachment to preserve FilePath and UploadedAt
                var existingAttachment = await _context.Attachments.AsNoTracking()
                    .FirstOrDefaultAsync(a => a.AttachmentId == id);

                if (existingAttachment == null)
                    return NotFound();

                // Preserve FilePath and UploadedAt if not changing
                attachment.FilePath = existingAttachment.FilePath;
                attachment.UploadedAt = existingAttachment.UploadedAt;

                _context.Update(attachment);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AttachmentExists(attachment.AttachmentId))
                    return NotFound();
                else
                    throw;
            }
        }



        /// <summary>
        /// Displays the confirmation page before deleting an attachment.
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                // Retrieve the attachment including Task for deletion confirmation.
                var attachment = await _context.Attachments
                    .Include(a => a.Task)                            // Include Task navigation property
                    .FirstOrDefaultAsync(a => a.AttachmentId == id); // Filter by attachment ID

                if (attachment == null) return NotFound();

                return View(attachment);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving attachment for deletion: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Confirms deletion and removes the attachment and its file from the server.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Find the attachment by ID.
                var attachment = await _context.Attachments.FindAsync(id);
                if (attachment == null) return NotFound();

                // Build full path to the file on disk.
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "attachments");
                var fileName = Path.GetFileName(attachment.FilePath);
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Delete the physical file if it exists.
                if (System.IO.File.Exists(filePath))
                {
                    // Remove the file from disk.
                    System.IO.File.Delete(filePath); 
                }

                // Remove the attachment record from the database.
                _context.Attachments.Remove(attachment);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred while deleting the attachment: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Checks if an attachment exists in the database.
        /// </summary>
        private bool AttachmentExists(int id)
        {
            return _context.Attachments.Any(e => e.AttachmentId == id);
        }
    }
}
