using System.Globalization;
using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Dtos;

namespace PayHub.Reconciler.Infrastructure.Services;

/// <summary>
/// Parser for eTranzact transaction CSV files
/// </summary>
public class ETranzactFileParser
{
    private readonly ILogger<ETranzactFileParser> _logger;

    public ETranzactFileParser(ILogger<ETranzactFileParser> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Parses eTranzact CSV file and extracts transaction details
    /// </summary>
    public async Task<List<ETranzactTransactionDto>> ParseAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var transactions = new List<ETranzactTransactionDto>();

        try
        {
            using var reader = new StreamReader(filePath);

            // Read header line
            var headerLine = await reader.ReadLineAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(headerLine))
            {
                _logger.LogWarning("eTranzact file has no header: {FileName}", Path.GetFileName(filePath));
                return transactions;
            }

            // Read and parse transaction lines
            string? line;
            int lineNumber = 1;

            while ((line = await reader.ReadLineAsync(cancellationToken)) != null)
            {
                lineNumber++;

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var transaction = ParseTransactionLine(line, lineNumber);
                if (transaction != null)
                {
                    transactions.Add(transaction);
                }
            }

            _logger.LogInformation("Parsed {Count} transactions from eTranzact file: {FileName}",
                transactions.Count, Path.GetFileName(filePath));

            return transactions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing eTranzact file: {FileName}", Path.GetFileName(filePath));
            throw;
        }
    }

    /// <summary>
    /// Parses a single transaction line from the CSV
    /// </summary>
    private ETranzactTransactionDto? ParseTransactionLine(string line, int lineNumber)
    {
        try
        {
            // Parse CSV line with quoted values
            var fields = ParseCsvLine(line);

            // eTranzact files have 17 columns
            if (fields.Count < 17)
            {
                _logger.LogWarning("Invalid transaction line {LineNumber} - expected 17 fields, got {Count}",
                    lineNumber, fields.Count);
                return null;
            }

            return new ETranzactTransactionDto
            {
                TransDate = ParseDateTime(fields[0]),
                TransType = fields[1],
                TransType1 = fields[2],
                CardNum = fields[3].TrimStart('\''), // Remove leading apostrophe
                TransDescr = fields[4],
                MerchantCode = fields[5].TrimStart('\''),
                MerchantAcct = fields[6].TrimStart('\''),
                TransAmount = ParseDecimal(fields[7]),
                Fee = ParseDecimal(fields[8]),
                Rrn = fields[9],
                EtranzactReference = fields[10],
                StartDate = ParseDateTime(fields[11]),
                EndDate = ParseDateTime(fields[12]),
                BankFee = ParseDecimal(fields[13]),
                SenderBank = fields[14],
                SenderName = fields[15],
                SenderBankInternalReference = fields[16].TrimStart('\'')
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse transaction line {LineNumber}: {Line}",
                lineNumber, line.Substring(0, Math.Min(100, line.Length)));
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

            if (c == '\'' && !inQuotes)
            {
                // Single quote at start of field - skip it, it's just for Excel formatting
                if (currentField.Length == 0 && i + 1 < line.Length && line[i + 1] != ',')
                {
                    currentField.Append(c);
                }
                continue;
            }
            else if (c == '\"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                {
                    // Double quote - add single quote to field
                    currentField.Append('\"');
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
                fields.Add(currentField.ToString().Trim());
                currentField.Clear();
            }
            else
            {
                currentField.Append(c);
            }
        }

        // Add last field
        fields.Add(currentField.ToString().Trim());

        return fields;
    }

    /// <summary>
    /// Parses decimal value from eTranzact format
    /// </summary>
    private decimal ParseDecimal(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return 0m;
        }

        value = value.Trim();

        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
        {
            return result;
        }

        _logger.LogWarning("Failed to parse decimal: {Value}", value);
        return 0m;
    }

    /// <summary>
    /// Parses datetime from eTranzact format (e.g., "12/19/2025 12:20:05")
    /// </summary>
    private DateTime ParseDateTime(string dateTimeStr)
    {
        if (string.IsNullOrWhiteSpace(dateTimeStr))
        {
            return DateTime.MinValue;
        }

        dateTimeStr = dateTimeStr.Trim();

        var formats = new[]
        {
            "M/d/yyyy H:mm:ss",
            "M/d/yyyy HH:mm:ss",
            "MM/dd/yyyy HH:mm:ss",
            "M/d/yyyy h:mm:ss tt",
            "MM/dd/yyyy h:mm:ss tt",
            "yyyy-MM-dd HH:mm:ss",
            "dd/MM/yyyy HH:mm:ss"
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
