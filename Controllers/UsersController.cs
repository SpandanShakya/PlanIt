using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIt.Data;
using PlanIt.Models;

namespace PlanIt.Controllers
{
    /// <summary>
    /// Handles CRUD operations and related actions for Users.
    /// </summary>
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Displays a list of all users.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                // Retrieve all users from the database.
                return View(await _context.Users.ToListAsync());
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving users: {ex.Message}");
                return View(new List<User>());
            }
        }

        /// <summary>
        /// Displays details for a specific user.
        /// </summary>
        /// <param name="id">The ID of the user to display.</param>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                // Retrieve the user by ID.
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == id);

                if (user == null)
                    return NotFound();

                return View(user);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving user details: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Returns the view for creating a new user.
        /// </summary>
        public IActionResult Create()
        {
            // Initialize a new User instance for the view.
            var newUser = new User();
            return View(newUser);
        }

        /// <summary>
        /// Handles user creation and stores the new record in the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,FullName,Email,PasswordHash,Role,CreatedAt")] User user)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Add the new user to the context to track for insertion.
                    _context.Add(user);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"An error occurred while creating the user: {ex.Message}");
                }
            }

            return View(user);
        }

        /// <summary>
        /// Displays the edit view for an existing user.
        /// </summary>
        /// <param name="id">The ID of the user to edit.</param>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                // Retrieve the user to edit.
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                    return NotFound();

                return View(user);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving user for edit: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Updates user information in the database.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserId,FullName,Email,PasswordHash,Role,CreatedAt")] User user)
        {
            if (id != user.UserId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Update the user record in the database.
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.UserId))
                        return NotFound();
                    else
                        throw;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"An error occurred while updating the user: {ex.Message}");
                    return View(user);
                }
            }

            return View(user);
        }

        /// <summary>
        /// Displays the confirmation page before deleting a user.
        /// </summary>
        /// <param name="id">The ID of the user to delete.</param>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                // Retrieve the user to confirm deletion.
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == id);

                if (user == null)
                    return NotFound();

                return View(user);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error retrieving user for deletion: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Confirms deletion and removes the user from the database.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Find the user by ID.
                var user = await _context.Users.FindAsync(id);

                // Remove the user from the context if found.
                if (user != null)
                {
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred while deleting the user: {ex.Message}");
                return View();
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Checks if a user exists in the database.
        /// </summary>
        /// <param name="id">The user ID to check.</param>
        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}
