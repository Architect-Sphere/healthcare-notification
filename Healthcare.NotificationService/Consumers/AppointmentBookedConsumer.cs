using System;
using System.Threading.Tasks;
using Healthcare.Common.Events;
using Healthcare.NotificationService.Data;
using Healthcare.NotificationService.Hubs;
using Healthcare.NotificationService.Models;
using MassTransit;
using Microsoft.AspNetCore.SignalR;

namespace Healthcare.NotificationService.Consumers
{
    public class AppointmentBookedConsumer : IConsumer<AppointmentBookedEvent>
    {
        private readonly NotificationDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;

        public AppointmentBookedConsumer(NotificationDbContext context, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task Consume(ConsumeContext<AppointmentBookedEvent> context)
        {
            var evt = context.Message;

            // Notification for Patient
            var patientNotification = new Notification
            {
                Id = Guid.NewGuid(),
                UserId = evt.PatientId,
                Title = "Appointment Booked Successfully",
                Message = $"Your appointment with {evt.DoctorName} is scheduled on {evt.AppointmentDate.ToString("MMMM dd, yyyy h:mm tt")}.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            // Notification for Doctor
            var doctorNotification = new Notification
            {
                Id = Guid.NewGuid(),
                UserId = evt.DoctorId,
                Title = "New Appointment Scheduled",
                Message = $"A patient has scheduled a consultation with you on {evt.AppointmentDate.ToString("MMMM dd, yyyy h:mm tt")}.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(patientNotification);
            _context.Notifications.Add(doctorNotification);
            await _context.SaveChangesAsync();

            // Stream to Patient
            await _hubContext.Clients.Group(evt.PatientId.ToString())
                .SendAsync("ReceiveNotification", patientNotification);

            // Stream to Doctor
            await _hubContext.Clients.Group(evt.DoctorId.ToString())
                .SendAsync("ReceiveNotification", doctorNotification);
        }
    }
}
