using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Dtos;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;

namespace PayHub.Reconciler.Application.Services;

/// <summary>
/// Service for reconciling transfer transactions from external providers
/// </summary>
public class TransferReconciliationService
{
    private readonly IPayHubTransactionRepository _payHubTransactionRepository;
    private readonly ILogger<TransferReconciliationService> _logger;

    public TransferReconciliationService(
        IPayHubTransactionRepository payHubTransactionRepository,
        ILogger<TransferReconciliationService> logger)
    {
        _payHubTransactionRepository = payHubTransactionRepository;
        _logger = logger;
    }

    /// <summary>
    /// Reconciles a NIBSS transaction with PayHub records
    /// </summary>
    public async Task ReconcileNibssTransactionAsync(
        NibssTransactionDto nibssTransaction,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Reconciling NIBSS transaction: SessionId={SessionId}, Amount={Amount}, Response={Response}",
                nibssTransaction.SessionId,
                nibssTransaction.Amount,
                nibssTransaction.Response);

            // Find PayHub transaction by TransactionId
            var payHubTransaction = await _payHubTransactionRepository.GetByTransactionIdAsync(
                nibssTransaction.SessionId,
                cancellationToken);

            if (payHubTransaction != null)
            {
                // Check if both PayHub transaction and provider response indicate success
                bool payHubSuccessful = IsPayHubTransactionSuccessful(payHubTransaction);
                bool providerSuccessful = IsNibssResponseSuccessful(nibssTransaction.Response);

                if (payHubSuccessful && providerSuccessful)
                {
                    // Both successful - mark as reconciled
                    payHubTransaction.MarkAsReconciled(
                        $"NIBSS: {nibssTransaction.Response} - {nibssTransaction.Narration}");

                    _logger.LogInformation(
                        "Successfully reconciled NIBSS transaction: SessionId={SessionId} - Both PayHub and provider successful",
                        nibssTransaction.SessionId);
                }
                else if (!payHubSuccessful && !providerSuccessful)
                {
                    // Both failed - mark as reconciled with failure note
                    payHubTransaction.MarkAsReconciled(
                        $"NIBSS: Transaction failed in both systems - Response: {nibssTransaction.Response}");

                    _logger.LogWarning(
                        "Reconciled NIBSS transaction as failed: SessionId={SessionId} - Both PayHub and provider failed",
                        nibssTransaction.SessionId);
                }
                else
                {
                    // Mismatch - PayHub says one thing, provider says another
                    payHubTransaction.MarkAsNotReconciled(
                        $"NIBSS: Mismatch detected - PayHub: {payHubTransaction.Status}, Provider Response: {nibssTransaction.Response}");

                    _logger.LogError(
                        "Reconciliation mismatch for NIBSS transaction: SessionId={SessionId} - PayHub successful={PayHubStatus}, Provider successful={ProviderResponse}",
                        nibssTransaction.SessionId,
                        payHubSuccessful,
                        nibssTransaction.Response);
                }

                await _payHubTransactionRepository.UpdateAsync(payHubTransaction, cancellationToken);
            }
            else
            {
                // PayHub transaction doesn't exist - create placeholder
                var newTransaction = PayHubTransaction.Create(
                    transactionId: nibssTransaction.SessionId,
                    amount: nibssTransaction.Amount,
                    currency: "NGN",
                    transactionDate: nibssTransaction.TransactionTime,
                    customerReference: nibssTransaction.DestinationAccountNo,
                    description: $"Provider transaction - {nibssTransaction.Narration}",
                    transactionType: nibssTransaction.TransactionType,
                    providerName: "NIBSS",
                    status: TransactionStatus.ProviderOnly
                );

                await _payHubTransactionRepository.CreateAsync(newTransaction, cancellationToken);

                _logger.LogWarning(
                    "NIBSS transaction arrived before PayHub record: SessionId={SessionId}",
                    nibssTransaction.SessionId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error reconciling NIBSS transaction: SessionId={SessionId}",
                nibssTransaction.SessionId);
            throw;
        }
    }

    /// <summary>
    /// Reconciles an eTranzact transaction with PayHub records
    /// </summary>
    public async Task ReconcileETranzactTransactionAsync(
        ETranzactTransactionDto etranzactTransaction,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Reconciling eTranzact transaction: Reference={Reference}, Amount={Amount}",
                etranzactTransaction.EtranzactReference,
                etranzactTransaction.TransAmount);

            // Find PayHub transaction by TransactionId
            var payHubTransaction = await _payHubTransactionRepository.GetByTransactionIdAsync(
                etranzactTransaction.EtranzactReference,
                cancellationToken);

            if (payHubTransaction != null)
            {
                // Check if both PayHub transaction and provider response indicate success
                bool payHubSuccessful = IsPayHubTransactionSuccessful(payHubTransaction);
                bool providerSuccessful = IsETranzactResponseSuccessful(etranzactTransaction);

                if (payHubSuccessful && providerSuccessful)
                {
                    // Both successful - mark as reconciled
                    payHubTransaction.MarkAsReconciled(
                        $"eTranzact: {etranzactTransaction.TransDescr}");

                    _logger.LogInformation(
                        "Successfully reconciled eTranzact transaction: Reference={Reference} - Both PayHub and provider successful",
                        etranzactTransaction.EtranzactReference);
                }
                else if (!payHubSuccessful && !providerSuccessful)
                {
                    // Both failed - mark as reconciled with failure note
                    payHubTransaction.MarkAsReconciled(
                        $"eTranzact: Transaction failed in both systems - {etranzactTransaction.TransDescr}");

                    _logger.LogWarning(
                        "Reconciled eTranzact transaction as failed: Reference={Reference} - Both PayHub and provider failed",
                        etranzactTransaction.EtranzactReference);
                }
                else
                {
                    // Mismatch - PayHub says one thing, provider says another
                    payHubTransaction.MarkAsNotReconciled(
                        $"eTranzact: Mismatch detected - PayHub: {payHubTransaction.Status}, Provider: {etranzactTransaction.TransDescr}");

                    _logger.LogError(
                        "Reconciliation mismatch for eTranzact transaction: Reference={Reference} - PayHub successful={PayHubStatus}, Provider data={ProviderDesc}",
                        etranzactTransaction.EtranzactReference,
                        payHubSuccessful,
                        etranzactTransaction.TransDescr);
                }

                await _payHubTransactionRepository.UpdateAsync(payHubTransaction, cancellationToken);
            }
            else
            {
                // PayHub transaction doesn't exist - create placeholder
                var newTransaction = PayHubTransaction.Create(
                    transactionId: etranzactTransaction.EtranzactReference,
                    amount: etranzactTransaction.TransAmount,
                    currency: "NGN",
                    transactionDate: etranzactTransaction.TransDate,
                    customerReference: etranzactTransaction.MerchantAcct,
                    description: $"Provider transaction - {etranzactTransaction.TransDescr}",
                    transactionType: etranzactTransaction.TransType,
                    providerName: "eTranzact",
                    status: TransactionStatus.ProviderOnly
                );

                await _payHubTransactionRepository.CreateAsync(newTransaction, cancellationToken);

                _logger.LogWarning(
                    "eTranzact transaction arrived before PayHub record: Reference={Reference}",
                    etranzactTransaction.EtranzactReference);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error reconciling eTranzact transaction: Reference={Reference}",
                etranzactTransaction.EtranzactReference);
            throw;
        }
    }

    /// <summary>
    /// Reconciles a PayHub transaction that arrived after provider transactions
    /// </summary>
    public async Task ReconcilePayHubTransactionAsync(
        PayHubTransaction payHubTransaction,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "PayHub transaction reconciliation will be handled when provider data arrives: {TransactionId}",
                payHubTransaction.TransactionId);

            // Reconciliation happens when provider data arrives and is matched
            // This method exists for future enhancements if needed
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error in PayHub transaction reconciliation: {TransactionId}",
                payHubTransaction.TransactionId);
            throw;
        }
    }

    /// <summary>
    /// Checks if PayHub transaction status indicates success
    /// </summary>
    private bool IsPayHubTransactionSuccessful(PayHubTransaction transaction)
    {
        var successStatuses = new[]
        {
            TransactionStatus.Processed.ToString(),
            TransactionStatus.Reconciled.ToString()
        };

        return successStatuses.Contains(transaction.Status, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines if a NIBSS response indicates success
    /// </summary>
    private bool IsNibssResponseSuccessful(string? response)
    {
        if (string.IsNullOrWhiteSpace(response))
        {
            return false;
        }

        // Common success response codes for NIBSS
        var successCodes = new[] { "00", "0", "Successful", "Success", "Approved" };
        return successCodes.Any(code => response.Contains(code, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Determines if an eTranzact response indicates success
    /// </summary>
    private bool IsETranzactResponseSuccessful(ETranzactTransactionDto transaction)
    {
        // Adjust based on actual eTranzact success criteria
        // For now, assuming if there's a valid reference and description, it's successful
        return !string.IsNullOrWhiteSpace(transaction.EtranzactReference) &&
               !transaction.TransDescr.Contains("failed", StringComparison.OrdinalIgnoreCase) &&
               !transaction.TransDescr.Contains("error", StringComparison.OrdinalIgnoreCase);
    }
}
