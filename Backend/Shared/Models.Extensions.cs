using System;
using System.Collections.Generic;

namespace AutoDetect.Shared.Models
{
    // Additional model extensions and utilities
    
    public partial class User
    {
        public virtual System.Collections.Generic.ICollection<BugReport> ReportedBugs { get; set; } = new List<BugReport>();
        public virtual System.Collections.Generic.ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
        public virtual System.Collections.Generic.ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    }

    public partial class BugReport
    {
        public string SeverityDisplay => Severity switch
        {
            "Critical" => "🔴 Critical",
            "High" => "🟠 High",
            "Medium" => "🟡 Medium",
            _ => "🟢 Low"
        };

        public string StatusDisplay => Status switch
        {
            "New" => "New",
            "Assigned" => "👤 Assigned",
            "In Progress" => "⏳ In Progress",
            "Resolved" => "✅ Resolved",
            "Closed" => "🔒 Closed",
            _ => Status
        };
    }

    public partial class Ticket
    {
        public string PriorityDisplay => Priority switch
        {
            "Critical" => "🔴 Critical",
            "High" => "🟠 High",
            "Medium" => "🟡 Medium",
            _ => "🟢 Low"
        };

        public string StatusDisplay => Status switch
        {
            "Open" => "📋 Open",
            "In Progress" => "⏳ In Progress",
            "Pending Review" => "👀 Pending Review",
            "Closed" => "✅ Closed",
            _ => Status
        };

        public int DaysOpen => (DateTime.UtcNow - CreatedAt).Days;
    }
}
