namespace PayHub.Reconciler.Application.Dtos;

/// <summary>
/// DTO for eTranzact transaction details
/// </summary>
public class ETranzactTransactionDto
{
    /// <summary>
    /// Transaction date and time
    /// </summary>
    public DateTime TransDate { get; set; }

    /// <summary>
    /// Transaction type
    /// </summary>
    public string TransType { get; set; } = string.Empty;

    /// <summary>
    /// Transaction type 1 (additional classification)
    /// </summary>
    public string TransType1 { get; set; } = string.Empty;

    /// <summary>
    /// Card number (masked)
    /// </summary>
    public string CardNum { get; set; } = string.Empty;

    /// <summary>
    /// Transaction description (sender to receiver info)
    /// </summary>
    public string TransDescr { get; set; } = string.Empty;

    /// <summary>
    /// Merchant code
    /// </summary>
    public string MerchantCode { get; set; } = string.Empty;

    /// <summary>
    /// Merchant account number
    /// </summary>
    public string MerchantAcct { get; set; } = string.Empty;

    /// <summary>
    /// Transaction amount
    /// </summary>
    public decimal TransAmount { get; set; }

    /// <summary>
    /// Transaction fee
    /// </summary>
    public decimal Fee { get; set; }

    /// <summary>
    /// Retrieval Reference Number
    /// </summary>
    public string Rrn { get; set; } = string.Empty;

    /// <summary>
    /// eTranzact reference number
    /// </summary>
    public string EtranzactReference { get; set; } = string.Empty;

    /// <summary>
    /// Start date of transaction period
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// End date of transaction period
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Bank fee
    /// </summary>
    public decimal BankFee { get; set; }

    /// <summary>
    /// Sender bank name
    /// </summary>
    public string SenderBank { get; set; } = string.Empty;

    /// <summary>
    /// Sender name
    /// </summary>
    public string SenderName { get; set; } = string.Empty;

    /// <summary>
    /// Sender bank internal reference
    /// </summary>
    public string SenderBankInternalReference { get; set; } = string.Empty;
}
