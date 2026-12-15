using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Healthcare.AuditService.Data;
using Healthcare.AuditService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.AuditService.Controllers
{
    [Route("api/audit")]
    [ApiController]
    public class AuditController : ControllerBase
    {
        private readonly AuditDbContext _context;

        public AuditController(AuditDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs()
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(100)
                .ToListAsync();

            return Ok(logs);
        }

        [HttpPost("log")]
        public async Task<IActionResult> WriteLog([FromBody] AuditLog logModel)
        {
            logModel.Id = Guid.NewGuid();
            logModel.Timestamp = DateTime.UtcNow;

            if (string.IsNullOrEmpty(logModel.IPAddress))
            {
                logModel.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            }

            _context.AuditLogs.Add(logModel);
            await _context.SaveChangesAsync();

            return Ok(logModel);
        }
    }
}
