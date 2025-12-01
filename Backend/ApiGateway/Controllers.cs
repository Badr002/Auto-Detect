using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AutoDetect.Shared.Models;
using AutoDetect.Shared.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AutoDetect.ApiGateway.Controllers
{
    /// <summary>
    /// API Gateway controller for managing bugs
    /// Acts as the single entry point for all bug-related operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BugsController : ControllerBase
    {
        private readonly AutoDetectDbContext _context;

        public BugsController(AutoDetectDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all bug reports with filtering and pagination
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BugReport>>> GetBugs(
            string status = null, 
            string severity = null, 
            int pageNumber = 1, 
            int pageSize = 10)
        {
            try
            {
                var query = _context.BugReports.AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(status))
                    query = query.Where(b => b.Status == status);

                if (!string.IsNullOrEmpty(severity))
                    query = query.Where(b => b.Severity == severity);

                // Pagination
                var totalCount = await query.CountAsync();
                var bugs = await query
                    .Include(b => b.ReportedByUser)
                    .Include(b => b.AssignedToUser)
                    .OrderByDescending(b => b.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    data = bugs,
                    totalCount = totalCount,
                    pageNumber = pageNumber,
                    pageSize = pageSize,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Get bug report by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<BugReport>> GetBug(Guid id)
        {
            try
            {
                var bug = await _context.BugReports
                    .Include(b => b.ReportedByUser)
                    .Include(b => b.AssignedToUser)
                    .FirstOrDefaultAsync(b => b.BugId == id);

                if (bug == null)
                    return NotFound();

                return Ok(bug);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Create a new bug report from a user
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<BugReport>> CreateBug([FromBody] BugReport bug)
        {
            try
            {
                if (bug == null)
                    return BadRequest("Bug data is required");

                if (string.IsNullOrEmpty(bug.Title) || string.IsNullOrEmpty(bug.Description))
                    return BadRequest("Title and Description are required");

                bug.BugId = Guid.NewGuid();
                bug.CreatedAt = DateTime.UtcNow;
                bug.Status = "New";
                bug.Severity = bug.Severity ?? "Medium";

                _context.BugReports.Add(bug);
                await _context.SaveChangesAsync();

                // Log workflow
                await LogWorkflowAction("BugCreated", bug.BugId, null, "User", "New bug report created");

                return Ok(new { success = true, data = bug, message = "Bug created successfully" });
            }
            catch (DbUpdateException dbEx)
            {
                System.Console.WriteLine($"Database Error: {dbEx.InnerException?.Message}");
                return StatusCode(500, new { success = false, message = "Failed to save bug to database", error = dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Error creating bug", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing bug report
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<BugReport>> UpdateBug(Guid id, [FromBody] BugReport bugUpdates)
        {
            try
            {
                var bug = await _context.BugReports.FindAsync(id);
                if (bug == null)
                    return NotFound();

                // Update fields
                bug.Title = bugUpdates.Title ?? bug.Title;
                bug.Description = bugUpdates.Description ?? bug.Description;
                bug.Severity = bugUpdates.Severity ?? bug.Severity;
                bug.Status = bugUpdates.Status ?? bug.Status;
                bug.AssignedTo = bugUpdates.AssignedTo ?? bug.AssignedTo;
                bug.UpdatedAt = DateTime.UtcNow;

                if (bugUpdates.Status == "Resolved")
                    bug.ResolvedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Log workflow
                await LogWorkflowAction("BugUpdated", bug.BugId, null, "User", $"Bug status changed to {bug.Status}");

                return Ok(bug);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Delete a bug report
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBug(Guid id)
        {
            try
            {
                var bug = await _context.BugReports.FindAsync(id);
                if (bug == null)
                    return NotFound();

                _context.BugReports.Remove(bug);
                await _context.SaveChangesAsync();

                await LogWorkflowAction("BugDeleted", bug.BugId, null, "User", "Bug report deleted");

                return Ok(new { message = "Bug deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        private async Task LogWorkflowAction(string action, Guid? bugId, Guid? ticketId, string triggeredBy, string details)
        {
            var log = new WorkflowLog
            {
                LogId = Guid.NewGuid(),
                BugId = bugId,
                TicketId = ticketId,
                Action = action,
                TriggeredBy = triggeredBy,
                Details = details,
                Status = "Success",
                CreatedAt = DateTime.UtcNow
            };

            _context.WorkflowLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }

    /// <summary>
    /// API Gateway controller for managing tickets
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly AutoDetectDbContext _context;

        public TicketsController(AutoDetectDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all tickets with filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetTickets(
            string status = null, 
            string priority = null, 
            Guid? assignedTo = null,
            int pageNumber = 1, 
            int pageSize = 10)
        {
            try
            {
                var query = _context.Tickets.AsQueryable();

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(t => t.Status == status);

                if (!string.IsNullOrEmpty(priority))
                    query = query.Where(t => t.Priority == priority);

                if (assignedTo.HasValue)
                    query = query.Where(t => t.AssignedTo == assignedTo);

                var totalCount = await query.CountAsync();
                var tickets = await query
                    .Include(t => t.CreatedByUser)
                    .Include(t => t.AssignedToUser)
                    .Include(t => t.Manager)
                    .OrderByDescending(t => t.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    data = tickets,
                    totalCount = totalCount,
                    pageNumber = pageNumber,
                    pageSize = pageSize,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Get ticket by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Ticket>> GetTicket(Guid id)
        {
            try
            {
                var ticket = await _context.Tickets
                    .Include(t => t.CreatedByUser)
                    .Include(t => t.AssignedToUser)
                    .Include(t => t.Manager)
                    .Include(t => t.Comments)
                    .FirstOrDefaultAsync(t => t.TicketId == id);

                if (ticket == null)
                    return NotFound();

                return Ok(ticket);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Create a new ticket
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Ticket>> CreateTicket(Ticket ticket)
        {
            try
            {
                // Manual validation since we handle defaults
                if (ticket == null)
                    return BadRequest(new { success = false, message = "Ticket data is required" });

                if (string.IsNullOrEmpty(ticket.Title) || string.IsNullOrEmpty(ticket.Description))
                    return BadRequest(new { success = false, message = "Title and Description are required" });

                ticket.TicketId = Guid.NewGuid();
                ticket.TicketNumber = $"TKT-{DateTime.UtcNow:yyyyMMddHHmmss}";
                ticket.CreatedAt = DateTime.UtcNow;
                ticket.Status = ticket.Status ?? "Open";
                ticket.Priority = ticket.Priority ?? "Normal";

                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, data = ticket, message = "Ticket created successfully" });
            }
            catch (DbUpdateException dbEx)
            {
                System.Console.WriteLine($"Database Error: {dbEx.InnerException?.Message}");
                return StatusCode(500, new { success = false, message = "Failed to save ticket to database", error = dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Error creating ticket", error = ex.Message });
            }
        }

        /// <summary>
        /// Assign ticket to a developer
        /// </summary>
        [HttpPut("{id}/assign")]
        public async Task<ActionResult<Ticket>> AssignTicket(Guid id, [FromBody] dynamic assignmentData)
        {
            try
            {
                var ticket = await _context.Tickets.FindAsync(id);
                if (ticket == null)
                    return NotFound();

                Guid assignToId = Guid.Parse(assignmentData.assignedTo.ToString());
                ticket.AssignedTo = assignToId;
                ticket.Status = "Assigned";
                ticket.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(ticket);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Add comment to ticket
        /// </summary>
        [HttpPost("{id}/comments")]
        public async Task<ActionResult<TicketComment>> AddComment(Guid id, [FromBody] TicketComment comment)
        {
            try
            {
                var ticket = await _context.Tickets.FindAsync(id);
                if (ticket == null)
                    return NotFound();

                comment.CommentId = Guid.NewGuid();
                comment.TicketId = id;
                comment.CreatedAt = DateTime.UtcNow;

                _context.TicketComments.Add(comment);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetTicket), new { id = comment.TicketId }, comment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Close a ticket
        /// </summary>
        [HttpPut("{id}/close")]
        public async Task<ActionResult<Ticket>> CloseTicket(Guid id)
        {
            try
            {
                var ticket = await _context.Tickets.FindAsync(id);
                if (ticket == null)
                    return NotFound();

                ticket.Status = "Closed";
                ticket.ClosedAt = DateTime.UtcNow;
                ticket.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(ticket);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }

    /// <summary>
    /// API Gateway controller for user management
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AutoDetectDbContext _context;

        public UsersController(AutoDetectDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all users
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers(string role = null)
        {
            try
            {
                var query = _context.Users.AsQueryable();

                if (!string.IsNullOrEmpty(role))
                    query = query.Where(u => u.Role == role);

                var users = await query.ToListAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(Guid id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                    return NotFound();

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
