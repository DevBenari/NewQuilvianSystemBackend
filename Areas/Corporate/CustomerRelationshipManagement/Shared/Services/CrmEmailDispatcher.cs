using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Notification;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Kirim email CRM lewat <see cref="SmtpEmailSender"/> lalu catat satu <see cref="CrmEmailAttempt"/>
/// per percobaan (<c>J12</c>, <c>INT-15</c>).
///
/// <para>
/// <b>Penyimpanan.</b> Percobaan disimpan dengan <c>SaveChangesAsync</c> pada konteks pemanggil, sehingga
/// perubahan pemanggil yang sudah dilacak (mis. status undangan) ikut tersimpan dalam penyimpanan yang
/// sama. Pemanggil yang memerlukan transaksi membukanya sendiri sebelum memanggil.
/// </para>
///
/// <para>
/// <b>Privasi</b> (<c>NFR-017</c>). Alamat tujuan dan isi pesan tidak disimpan di percobaan maupun log.
/// <see cref="CrmEmailAttemptOutcome.EmailDisabled"/> tidak dicoba ulang; layar pengaturan menampilkan
/// "Email dimatikan".
/// </para>
/// </summary>
public class CrmEmailDispatcher
{
    public const string FailureNoAddress = "NoAddress";
    public const string FailureSend = "SendFailed";
    public const string FailureUnexpected = "Unexpected";

    private readonly ApplicationDbContext _dbContext;
    private readonly SmtpEmailSender _emailSender;
    private readonly ILogger<CrmEmailDispatcher> _logger;

    public CrmEmailDispatcher(
        ApplicationDbContext dbContext,
        SmtpEmailSender emailSender,
        ILogger<CrmEmailDispatcher> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<CrmEmailAttemptOutcome> SendAsync(
        CrmEmailSourceType sourceType,
        Guid sourceId,
        string? toAddress,
        string subject,
        string plainTextBody,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(sourceType))
        {
            throw new ArgumentOutOfRangeException(nameof(sourceType), sourceType, "Sumber email tidak dikenal.");
        }

        if (sourceId == Guid.Empty)
        {
            throw new ArgumentException("Sumber email wajib diisi.", nameof(sourceId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        ArgumentException.ThrowIfNullOrWhiteSpace(plainTextBody);

        CrmEmailAttemptOutcome outcome;
        string? failureCategory = null;

        if (string.IsNullOrWhiteSpace(toAddress))
        {
            outcome = CrmEmailAttemptOutcome.Failed;
            failureCategory = FailureNoAddress;
        }
        else
        {
            try
            {
                var sent = await _emailSender.SendAsync(
                    new EmailMessage(toAddress.Trim(), subject, plainTextBody),
                    cancellationToken);

                (outcome, failureCategory) = sent switch
                {
                    EmailSendOutcome.Sent => (CrmEmailAttemptOutcome.Sent, (string?)null),
                    EmailSendOutcome.Disabled => (CrmEmailAttemptOutcome.EmailDisabled, null),
                    _ => (CrmEmailAttemptOutcome.Failed, FailureSend)
                };
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning("Email CRM {SourceType} {SourceId} gagal: {ErrorType}.", sourceType, sourceId, ex.GetType().Name);
                outcome = CrmEmailAttemptOutcome.Failed;
                failureCategory = FailureUnexpected;
            }
        }

        var attemptedAt = CrmTime.ToUtc(nowUtc);
        _dbContext.CrmEmailAttempts.Add(new CrmEmailAttempt
        {
            SourceType = sourceType,
            SourceId = sourceId,
            AttemptedAt = attemptedAt,
            Outcome = outcome,
            FailureCategory = failureCategory,
            CreateDateTime = attemptedAt
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return outcome;
    }

    /// <summary>Jumlah percobaan gagal untuk satu sumber; undangan survei dicoba ulang paling banyak 3 kali.</summary>
    public Task<int> CountFailedAttemptsAsync(
        CrmEmailSourceType sourceType,
        Guid sourceId,
        CancellationToken cancellationToken = default) =>
        _dbContext.CrmEmailAttempts
            .AsNoTracking()
            .CountAsync(
                x => x.SourceType == sourceType && x.SourceId == sourceId && x.Outcome == CrmEmailAttemptOutcome.Failed && !x.IsDelete,
                cancellationToken);
}
