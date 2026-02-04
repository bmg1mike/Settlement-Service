using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Dtos;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Services;

/// <summary>
/// Service to map NIBSS settlement report data to PayHub transaction format
/// </summary>
public class NibssSettlementMapper
{
    private readonly ILogger<NibssSettlementMapper> _logger;

    public NibssSettlementMapper(ILogger<NibssSettlementMapper> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Maps NIBSS settlement DTO to PayHub transaction entity
    /// </summary>
    public PayHubTransaction MapToPayHubTransaction(
        NibssTransactionDto nibssDto,
        Guid? fileProcessingRecordId = null)
    {
        // Determine if transaction was successful based on response
        bool isSuccessful = IsNibssResponseSuccessful(nibssDto.Response);

        // Calculate breakdown (NIBSS doesn't provide fee breakdown, use placeholders)
        decimal principalAmount = nibssDto.Amount; // Actual amount transferred
        decimal fee = 0m; // TODO: Get from fee configuration based on amount
        decimal vat = 0m; // TODO: Calculate based on fee

        var transaction = PayHubTransaction.Create(
            payHubReference: nibssDto.SessionId, // Use SessionId as PayHub reference
            switchName: "NIBSS",
            transactionTimestamp: nibssDto.TransactionTime,
            transactionDatetime: nibssDto.TransactionTime,
            currency: "NGN",
            totalDebit: nibssDto.Amount,
            principalAmount: principalAmount,
            payHubStatus: isSuccessful ? "Successful" : "Failed",
            switchReference: nibssDto.Last12DigitsOfSessionId,
            channel: nibssDto.Channel,
            senderName: nibssDto.OriginatorBiller,
            senderAccount: null, // Not in NIBSS report - needs core banking lookup
            senderInstitution: nibssDto.OriginatorInstitution,
            beneficiaryAccount: nibssDto.DestinationAccountNo,
            beneficiaryInstitution: nibssDto.DestinationInstitution,
            switchResponseCode: nibssDto.Response,
            isReversed: false,
            reversalStatus: null,
            reversalDatetime: null,
            transactionFee: fee,
            vat: vat,
            otherLevy1EMT: 0m,
            otherLevy2: 0m,
            sessionId: nibssDto.SessionId,
            switchResponseCodeNarration: nibssDto.Narration,
            sendersBVN: null, // Not in NIBSS report
            customerId: null, // Needs core banking lookup
            branchCode: null, // Needs core banking lookup
            fileProcessingRecordId: fileProcessingRecordId
        );

        return transaction;
    }

    /// <summary>
    /// Checks if NIBSS response indicates successful transaction
    /// Per requirements: Only "Approved" or "Completed Successfully" are successful
    /// </summary>
    public bool IsNibssResponseSuccessful(string response)
    {
        if (string.IsNullOrWhiteSpace(response))
        {
            return false;
        }

        var normalizedResponse = response.Trim();

        return normalizedResponse.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
               normalizedResponse.Equals("Approved or Completed Successfully", StringComparison.OrdinalIgnoreCase) ||
               normalizedResponse.Equals("Completed Successfully", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Extracts session ID from NIBSS filename (e.g., "NIP_232_outwards report.csv")
    /// </summary>
    public string? ExtractSessionFromFileName(string fileName)
    {
        try
        {
            // Expected format: NIP_<SessionID>_outwards report.csv
            var parts = Path.GetFileNameWithoutExtension(fileName).Split('_');
            if (parts.Length >= 2 && parts[0] == "NIP")
            {
                return parts[1]; // Return session ID (e.g., "232")
            }

            _logger.LogWarning("Could not extract session ID from NIBSS filename: {FileName}", fileName);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extracting session ID from filename: {FileName}", fileName);
            return null;
        }
    }
}
