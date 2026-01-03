using System.Globalization;
using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Dtos;

namespace PayHub.Reconciler.Infrastructure.Services;

/// <summary>
/// Parser for NIBSS transaction CSV files
/// </summary>
public class NibssFileParser
{
    private readonly ILogger<NibssFileParser> _logger;

    public NibssFileParser(ILogger<NibssFileParser> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Parses NIBSS CSV file and extracts transaction details only
    /// </summary>
    public async Task<List<NibssTransactionDto>> ParseAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var transactions = new List<NibssTransactionDto>();

        try
        {
            using var reader = new StreamReader(filePath);
            string? line;
            var isInTransactionSection = false;
            var transactionHeaderFound = false;

            while ((line = await reader.ReadLineAsync(cancellationToken)) != null)
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                // Check if this is a transaction details header line
                if (line.Contains("S/N") && line.Contains("CHANNEL") && line.Contains("SESSION ID") &&
                    line.Contains("TRANSACTION TYPE") && line.Contains("AMOUNT"))
                {
                    isInTransactionSection = true;
                    transactionHeaderFound = true;
                    continue; // Skip header line
                }

                // Check if we've reached a summary section (ends transaction section)
                if (line.Contains("DESTINATION INSTITUTION SUMMARY") ||
                    line.Contains("TRANSACTION TYPE") && line.Contains("TOTAL AMOUNT") && line.Contains("TRANSACTION VOLUME"))
                {
                    isInTransactionSection = false;
                    transactionHeaderFound = false;
                    continue;
                }

                // Check if this is a new destination bank section header
                if (line.StartsWith("\"DESTINATION >>"))
                {
                    isInTransactionSection = false;
                    transactionHeaderFound = false;
                    continue;
                }

                // Parse transaction data if we're in a transaction section
                if (isInTransactionSection && transactionHeaderFound)
                {
                    var transaction = ParseTransactionLine(line);
                    if (transaction != null)
                    {
                        transactions.Add(transaction);
                    }
                }
            }

            _logger.LogInformation("Parsed {Count} transactions from NIBSS file: {FileName}",
                transactions.Count, Path.GetFileName(filePath));

            return transactions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing NIBSS file: {FileName}", Path.GetFileName(filePath));
            throw;
        }
    }

    /// <summary>
    /// Parses a single transaction line from the CSV
    /// </summary>
    private NibssTransactionDto? ParseTransactionLine(string line)
    {
        try
        {
            // Parse CSV line with quoted values
            var fields = ParseCsvLine(line);

            // NIBSS files have 15 columns
            if (fields.Count < 15)
            {
                _logger.LogWarning("Invalid transaction line - expected 15 fields, got {Count}: {Line}",
                    fields.Count, line.Substring(0, Math.Min(100, line.Length)));
                return null;
            }

            return new NibssTransactionDto
            {
                SerialNumber = fields[0],
                Channel = fields[1],
                SessionId = fields[2].TrimStart('\''), // Remove leading apostrophe
                TransactionType = fields[3],
                Response = fields[4],
                Amount = ParseAmount(fields[5]),
                TransactionTime = ParseDateTime(fields[6]),
                OriginatorInstitution = fields[7],
                OriginatorBiller = fields[8],
                DestinationInstitution = fields[9],
                DestinationAccountName = fields[10],
                DestinationAccountNo = fields[11],
                Narration = fields[12],
                PaymentReference = fields[13].TrimStart('\''), // Remove leading apostrophe
                Last12DigitsOfSessionId = fields[14].TrimStart('\'') // Remove leading apostrophe
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse transaction line: {Line}",
                line.Substring(0, Math.Min(100, line.Length)));
            return null;
        }
    }

    /// <summary>
    /// Parses CSV line handling quoted values correctly
    /// </summary>
    private List<string> ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var currentField = new System.Text.StringBuilder();
        var inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    // Double quote - add single quote to field
                    currentField.Append('"');
                    i++; // Skip next quote
                }
                else
                {
                    // Toggle quote state
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                // Field separator
                fields.Add(currentField.ToString());
                currentField.Clear();
            }
            else
            {
                currentField.Append(c);
            }
        }

        // Add last field
        fields.Add(currentField.ToString());

        return fields;
    }

    /// <summary>
    /// Parses amount from NIBSS format (e.g., "4000.00 ")
    /// </summary>
    private decimal ParseAmount(string amountStr)
    {
        if (string.IsNullOrWhiteSpace(amountStr))
        {
            return 0m;
        }

        // Remove spaces and parse
        amountStr = amountStr.Trim();

        if (decimal.TryParse(amountStr, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
        {
            return amount;
        }

        _logger.LogWarning("Failed to parse amount: {Amount}", amountStr);
        return 0m;
    }

    /// <summary>
    /// Parses datetime from NIBSS format (e.g., "'2025-12-18 16:28:55")
    /// </summary>
    private DateTime ParseDateTime(string dateTimeStr)
    {
        if (string.IsNullOrWhiteSpace(dateTimeStr))
        {
            return DateTime.MinValue;
        }

        // Remove leading apostrophe and parse
        dateTimeStr = dateTimeStr.TrimStart('\'').Trim();

        var formats = new[]
        {
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd H:mm:ss",
            "dd/MM/yyyy HH:mm:ss",
            "dd-MM-yyyy HH:mm:ss"
        };

        foreach (var format in formats)
        {
            if (DateTime.TryParseExact(dateTimeStr, format, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime result))
            {
                return result;
            }
        }

        _logger.LogWarning("Failed to parse datetime: {DateTime}", dateTimeStr);
        return DateTime.MinValue;
    }
}
