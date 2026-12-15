using System;

namespace Healthcare.AuditService.Models
{
    public class AuditLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        public Guid UserId { get; set; }
        
        public string UserEmail { get; set; } = string.Empty;
        
        public string Action { get; set; } = string.Empty; // e.g. Login, Generate Invoice, Issue Prescription
        
        public string IPAddress { get; set; } = string.Empty;
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        public string Details { get; set; } = string.Empty;
    }
}
