namespace PayHub.Reconciler.Application.Dtos;

/// <summary>
/// DTO for NIBSS transaction details from outward reports
/// </summary>
public class NibssTransactionDto
{
    /// <summary>
    /// Serial Number
    /// </summary>
    public string SerialNumber { get; set; } = string.Empty;

    /// <summary>
    /// Transaction channel (MOBILE PHONE, BANK TELLER, INTERNET BANKING, USSD)
    /// </summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>
    /// Unique session identifier (24 digits)
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// Type of transaction (e.g., Fund Transfer - Direct Credit)
    /// </summary>
    public string TransactionType { get; set; } = string.Empty;

    /// <summary>
    /// Transaction response/status (e.g., Approved or Completed Successfully)
    /// </summary>
    public string Response { get; set; } = string.Empty;

    /// <summary>
    /// Transaction amount
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Date and time when the transaction occurred
    /// </summary>
    public DateTime TransactionTime { get; set; }

    /// <summary>
    /// Originating institution/bank
    /// </summary>
    public string OriginatorInstitution { get; set; } = string.Empty;

    /// <summary>
    /// Name of the originator/biller (sender)
    /// </summary>
    public string OriginatorBiller { get; set; } = string.Empty;

    /// <summary>
    /// Destination institution/bank
    /// </summary>
    public string DestinationInstitution { get; set; } = string.Empty;

    /// <summary>
    /// Destination account holder name
    /// </summary>
    public string DestinationAccountName { get; set; } = string.Empty;

    /// <summary>
    /// Destination account number
    /// </summary>
    public string DestinationAccountNo { get; set; } = string.Empty;

    /// <summary>
    /// Transaction narration/description
    /// </summary>
    public string Narration { get; set; } = string.Empty;

    /// <summary>
    /// Payment reference
    /// </summary>
    public string PaymentReference { get; set; } = string.Empty;

    /// <summary>
    /// Last 12 digits of the session ID
    /// </summary>
    public string Last12DigitsOfSessionId { get; set; } = string.Empty;
}
