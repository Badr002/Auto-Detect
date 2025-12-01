using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoDetect.Shared.Models
{
    /// <summary>
    /// Represents a system user with role-based access
    /// </summary>
    [Table("Users")]
    public partial class User
    {
        [Key]
        public Guid UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [MaxLength(50)]
        public string Role { get; set; } // Engineer, Developer, Manager, Admin

        [Required]
        [MaxLength(100)]
        public string Department { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string FullName => $"{FirstName} {LastName}";
    }

    /// <summary>
    /// Represents a bug report created by engineers
    /// </summary>
    [Table("BugReports")]
    public partial class BugReport
    {
        [Key]
        public Guid BugId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [MaxLength(50)]
        public string Severity { get; set; } // Critical, High, Medium, Low

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } // New, Assigned, In Progress, Resolved, Closed

        [Required]
        public Guid ReportedBy { get; set; }

        public Guid? AssignedTo { get; set; }

        [Required]
        [MaxLength(200)]
        public string Module { get; set; }

        public string StackTrace { get; set; }

        public string ReproductionSteps { get; set; }

        [MaxLength(100)]
        public string Environment { get; set; }

        public string AIAnalysis { get; set; } // JSON format

        [Range(0, 100)]
        public decimal? ConfidenceScore { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ResolvedAt { get; set; }

        [ForeignKey(nameof(ReportedBy))]
        public virtual User ReportedByUser { get; set; }

        [ForeignKey(nameof(AssignedTo))]
        public virtual User AssignedToUser { get; set; }

        public virtual System.Collections.Generic.ICollection<Ticket> Tickets { get; set; }
    }

    /// <summary>
    /// Represents a ticket created from bug reports or manually
    /// </summary>
    [Table("Tickets")]
    public partial class Ticket
    {
        [Key]
        public Guid TicketId { get; set; }

        [MaxLength(50)]
        public string TicketNumber { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Open"; // Open, In Progress, Pending Review, Closed

        [MaxLength(50)]
        public string Priority { get; set; } = "Normal"; // Critical, High, Medium, Low

        public Guid? BugId { get; set; }

        [Required]
        public Guid CreatedBy { get; set; }

        public Guid? AssignedTo { get; set; }

        public Guid? ManagerId { get; set; }

        public string AIGeneratedSummary { get; set; }

        public string RecommendedAssignee { get; set; }

        [MaxLength(50)]
        public string RecommendedPriority { get; set; }

        [Range(0, 100)]
        public decimal? AutomationScore { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ClosedAt { get; set; }

        [ForeignKey(nameof(BugId))]
        public virtual BugReport Bug { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey(nameof(AssignedTo))]
        public virtual User AssignedToUser { get; set; }

        [ForeignKey(nameof(ManagerId))]
        public virtual User Manager { get; set; }

        public virtual System.Collections.Generic.ICollection<TicketComment> Comments { get; set; }
    }

    /// <summary>
    /// Represents comments on tickets for team communication
    /// </summary>
    [Table("TicketComments")]
    public class TicketComment
    {
        [Key]
        public Guid CommentId { get; set; }

        [Required]
        public Guid TicketId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(TicketId))]
        public virtual Ticket Ticket { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }
    }

    /// <summary>
    /// Logs for workflow automation actions
    /// </summary>
    [Table("WorkflowLogs")]
    public class WorkflowLog
    {
        [Key]
        public Guid LogId { get; set; }

        public Guid? TicketId { get; set; }

        public Guid? BugId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Action { get; set; }

        public string Details { get; set; }

        [MaxLength(100)]
        public string TriggeredBy { get; set; } // User, AIAgent, System

        [MaxLength(50)]
        public string Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Audit trail for compliance and tracking
    /// </summary>
    [Table("AuditTrail")]
    public class AuditTrail
    {
        [Key]
        public Guid AuditId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Action { get; set; }

        [MaxLength(100)]
        public string EntityType { get; set; }

        public Guid? EntityId { get; set; }

        public string OldValues { get; set; }

        public string NewValues { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }
    }

    /// <summary>
    /// Configuration for AI agents
    /// </summary>
    [Table("AIAgentConfigs")]
    public class AIAgentConfig
    {
        [Key]
        public Guid ConfigId { get; set; }

        [Required]
        [MaxLength(100)]
        public string AgentName { get; set; }

        [Required]
        [MaxLength(50)]
        public string AgentType { get; set; } // BugAnalyzer, TicketRouter, PriorityAssigner

        [Required]
        public string Configuration { get; set; } // JSON format

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// User notification preferences
    /// </summary>
    [Table("NotificationSettings")]
    public class NotificationSettings
    {
        [Key]
        public Guid NotificationId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        public bool NotifyOnBugReported { get; set; } = true;

        public bool NotifyOnTicketAssigned { get; set; } = true;

        public bool NotifyOnStatusChange { get; set; } = true;

        public bool NotifyOnComment { get; set; } = true;

        [MaxLength(50)]
        public string PreferredNotificationMethod { get; set; } // Email, InApp, Both

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }
    }

    /// <summary>
    /// Performance metrics for analytics
    /// </summary>
    [Table("PerformanceMetrics")]
    public class PerformanceMetric
    {
        [Key]
        public Guid MetricId { get; set; }

        [Required]
        [MaxLength(100)]
        public string MetricType { get; set; }

        [Required]
        public decimal Value { get; set; }

        [MaxLength(50)]
        public string Unit { get; set; }

        [MaxLength(50)]
        public string Period { get; set; } // Daily, Weekly, Monthly

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
