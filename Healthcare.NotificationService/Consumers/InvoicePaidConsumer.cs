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
    public class InvoicePaidConsumer : IConsumer<InvoicePaidEvent>
    {
        private readonly NotificationDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;

        public InvoicePaidConsumer(NotificationDbContext context, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task Consume(ConsumeContext<InvoicePaidEvent> context)
        {
            var evt = context.Message;

            // Notification for Patient
            var patientNotification = new Notification
            {
                Id = Guid.NewGuid(),
                UserId = evt.PatientId,
                Title = "Payment Received",
                Message = $"Your payment of {evt.Amount:C} for appointment invoice was successfully processed.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(patientNotification);
            await _context.SaveChangesAsync();

            // Stream to Patient
            await _hubContext.Clients.Group(evt.PatientId.ToString())
                .SendAsync("ReceiveNotification", patientNotification);
        }
    }
}
