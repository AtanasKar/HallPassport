using System.Net;
using System.Net.Mail;
using HallPassport.Server.Data;
using HallPassport.Server.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HallPassport.Server.Services;

public class EmailService(
    HallPassportDbContext db,
    IOptions<SmtpOptions> options,
    ILogger<EmailService> logger)
{
    private readonly SmtpOptions _smtp = options.Value;

    public async Task NotifyStudentGroupsAsync(
        IEnumerable<string> groups,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var groupList = groups
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Select(g => g.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToList();

            if (groupList.Count == 0)
            {
                logger.LogInformation("Email notify skipped: no student groups to notify.");
                return;
            }

            var recipients = await db.AppUsers
                .AsNoTracking()
                .Where(u =>
                    u.Role == UserRole.Student
                    && u.StudentGroup != null
                    && groupList.Contains(u.StudentGroup)
                    && u.Email != null
                    && u.Email != "")
                .Select(u => new { u.Email, u.FullName })
                .ToListAsync(cancellationToken);

            await SendToRecipientsAsync(
                recipients.Select(r => (r.Email!, r.FullName)),
                subject,
                body,
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "NotifyStudentGroupsAsync failed.");
        }
    }

    public async Task NotifyUserByIdAsync(
        int? userId,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        if (userId is null) return;
        await NotifyStudentsAndUsersAsync([], [userId.Value], subject, body, cancellationToken);
    }

    /// <summary>
    /// Notifies student groups and specific users in one pass (deduped by email).
    /// </summary>
    public async Task NotifyStudentsAndUsersAsync(
        IEnumerable<string> groups,
        IEnumerable<int> userIds,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var groupList = groups
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Select(g => g.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToList();
            var idList = userIds.Distinct().ToList();

            var recipients = new List<(string Email, string Name)>();

            if (groupList.Count > 0)
            {
                var students = await db.AppUsers
                    .AsNoTracking()
                    .Where(u =>
                        u.Role == UserRole.Student
                        && u.StudentGroup != null
                        && groupList.Contains(u.StudentGroup)
                        && u.Email != null
                        && u.Email != "")
                    .Select(u => new { u.Email, u.FullName })
                    .ToListAsync(cancellationToken);

                recipients.AddRange(students.Select(s => (s.Email!, s.FullName)));
            }

            if (idList.Count > 0)
            {
                var users = await db.AppUsers
                    .AsNoTracking()
                    .Where(u => idList.Contains(u.Id) && u.Email != null && u.Email != "")
                    .Select(u => new { u.Email, u.FullName })
                    .ToListAsync(cancellationToken);

                recipients.AddRange(users.Select(u => (u.Email!, u.FullName)));
            }

            await SendToRecipientsAsync(recipients, subject, body, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "NotifyStudentsAndUsersAsync failed.");
        }
    }

    async Task SendToRecipientsAsync(
        IEnumerable<(string Email, string Name)> recipients,
        string subject,
        string body,
        CancellationToken cancellationToken)
    {
        var unique = recipients
            .Where(r => !string.IsNullOrWhiteSpace(r.Email))
            .GroupBy(r => r.Email, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();

        if (unique.Count == 0)
        {
            logger.LogInformation("Email notify skipped: no recipients.");
            return;
        }

        if (!_smtp.Enabled)
        {
            foreach (var recipient in unique)
            {
                logger.LogInformation(
                    "SMTP disabled — would email {Email} ({Name}): {Subject}",
                    recipient.Email,
                    recipient.Name,
                    subject);
            }
            return;
        }

        if (string.IsNullOrWhiteSpace(_smtp.Host) || string.IsNullOrWhiteSpace(_smtp.FromEmail))
        {
            logger.LogWarning("SMTP enabled but Host/FromEmail missing — skip send.");
            return;
        }

        using var client = new SmtpClient(_smtp.Host, _smtp.Port)
        {
            EnableSsl = _smtp.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
        };

        if (!string.IsNullOrWhiteSpace(_smtp.UserName))
        {
            client.Credentials = new NetworkCredential(_smtp.UserName, _smtp.Password);
        }

        foreach (var recipient in unique)
        {
            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(_smtp.FromEmail, _smtp.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = false,
                };
                message.To.Add(new MailAddress(recipient.Email, recipient.Name));
                await client.SendMailAsync(message, cancellationToken);
                logger.LogInformation("Sent schedule email to {Email}", recipient.Email);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send schedule email to {Email}", recipient.Email);
            }
        }
    }
}
