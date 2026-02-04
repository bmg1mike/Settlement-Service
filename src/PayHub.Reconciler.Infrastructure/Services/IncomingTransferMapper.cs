using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Dtos;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Services;

/// <summary>
/// Service to map incoming transfer settlement data to PayHub transaction format
/// Handles the settlement file format: 232_INCOMING_TRANSFERS_DETAILS_*.CSV
/// </summary>
public class IncomingTransferMapper
{
    private readonly ILogger<IncomingTransferMapper> _logger;

    public IncomingTransferMapper(ILogger<IncomingTransferMapper> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Maps incoming transfer CSV row to PayHub transaction
    /// </summary>
    public PayHubTransaction? MapToPayHubTransaction(
        Dictionary<string, string> row,
        Guid? fileProcessingRecordId = null)
    {
        try
        {
            // Extract fields from CSV row
            string etranzactRef = GetValue(row, "ETRANZACT_REFERENCE");
            string senderBankRef = GetValue(row, "SENDER_BANK_INTERNAL_REFERENCE");
            string transDate = GetValue(row, "TRANS_DATE");
            string transAmount = GetValue(row, "TRANS_AMOUNT");
            string fee = GetValue(row, "FEE");
            string bankFee = GetValue(row, "BANK_FEE");
            string merchantAcct = GetValue(row, "MERCHANT_ACCT");
            string transDescr = GetValue(row, "TRANS_DESCR");
            string senderName = GetValue(row, "SENDER_NAME");
            string senderBank = GetValue(row, "SENDER_BANK");

            if (string.IsNullOrWhiteSpace(etranzactRef))
            {
                _logger.LogWarning("Skipping row - missing ETRANZACT_REFERENCE");
                return null;
            }

            decimal amount = ParseDecimal(transAmount);
            decimal feeAmount = ParseDecimal(fee);
            decimal bankFeeAmount = ParseDecimal(bankFee);
            DateTime transactionDate = ParseDateTime(transDate);

            var transaction = PayHubTransaction.Create(
                payHubReference: etranzactRef,
                switchName: "eTranzact", // Incoming transfers via eTranzact
                transactionTimestamp: transactionDate,
                transactionDatetime: transactionDate,
                currency: "NGN",
                totalDebit: amount,
                principalAmount: amount,
                payHubStatus: "Successful", // Incoming transfers are successful
                switchReference: senderBankRef,
                channel: "INTERBANK",
                senderName: senderName,
                senderAccount: null, // Not provided in incoming file
                senderInstitution: senderBank,
                beneficiaryAccount: merchantAcct,
                beneficiaryInstitution: "STERLING BANK", // Our bank
                switchResponseCode: "00", // Successful
                isReversed: false,
                reversalStatus: null,
                reversalDatetime: null,
                transactionFee: feeAmount,
                vat: 0m,
                otherLevy1EMT: bankFeeAmount,
                otherLevy2: 0m,
                sessionId: null,
                switchResponseCodeNarration: transDescr,
                sendersBVN: null,
                customerId: null,
                branchCode: null,
                fileProcessingRecordId: fileProcessingRecordId
            );

            return transaction;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error mapping incoming transfer row");
            return null;
        }
    }

    private string GetValue(Dictionary<string, string> row, string key)
    {
        return row.TryGetValue(key, out var value) ? value?.Trim() ?? string.Empty : string.Empty;
    }

    private decimal ParseDecimal(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return 0m;
        }

        if (decimal.TryParse(value.Trim(), out decimal result))
        {
            return result;
        }

        return 0m;
    }

    private DateTime ParseDateTime(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return DateTime.MinValue;
        }

        if (DateTime.TryParse(value.Trim(), out DateTime result))
        {
            return result;
        }

        return DateTime.MinValue;
    }

    /// <summary>
    /// Determines if an eTranzact response is successful
    /// For incoming transfers, response code "00" indicates success
    /// </summary>
    public bool IsETranzactResponseSuccessful(string responseCode)
    {
        if (string.IsNullOrWhiteSpace(responseCode))
        {
            return false;
        }

        var normalizedCode = responseCode.Trim();
        return normalizedCode == "00";
    }

    /// <summary>
    /// Extracts session ID from eTranzact file name
    /// Format: 232_INCOMING_TRANSFERS_DETAILS_*.CSV
    /// </summary>
    public string? ExtractSessionFromFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        // Example: 232_INCOMING_TRANSFERS_DETAILS_20240101.CSV
        // We'll use the date portion as session identifier
        var parts = fileName.Replace(".CSV", "").Replace(".csv", "").Split('_');
        if (parts.Length >= 4)
        {
            return parts[3]; // Return the date/time portion
        }

        return null;
    }
}
