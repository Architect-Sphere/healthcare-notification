using System;

namespace Healthcare.Common.Events
{
    public record AppointmentBookedEvent(
        Guid AppointmentId,
        Guid PatientId,
        Guid DoctorId,
        DateTime AppointmentDate,
        string PatientEmail,
        string DoctorName,
        decimal Fees
    );

    public record AppointmentCancelledEvent(
        Guid AppointmentId,
        Guid PatientId,
        string PatientEmail,
        DateTime AppointmentDate,
        string Reason
    );

    public record InvoiceGeneratedEvent(
        Guid InvoiceId,
        Guid AppointmentId,
        Guid PatientId,
        decimal Amount,
        string PatientEmail
    );

    public record InvoicePaidEvent(
        Guid InvoiceId,
        Guid AppointmentId,
        Guid PatientId,
        decimal Amount,
        string PatientEmail,
        DateTime PaidAt
    );

    public record SendEmailEvent(
        string ToEmail,
        string Subject,
        string Body
    );
}
