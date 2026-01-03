# PayHub.Reconciler File Watcher Service

## Overview

The MainWorker has been configured as a File Watcher service that monitors a directory for new files from different providers, processes them, and saves reconciliation records to the database.

## Configuration

### appsettings.json

```json
{
    "FileWatcher": {
        "MonitorDirectory": "./FileDrops",
        "ProcessedDirectory": "./FileDrops/Processed",
        "FailedDirectory": "./FileDrops/Failed",
        "CheckIntervalSeconds": 120,
        "FilePatterns": ["*.csv", "*.txt", "*.json", "*.xml"],
        "MaxFileSizeMB": 100,
        "Enabled": true,
        "RetryAttempts": 3,
        "RetryDelaySeconds": 30,
        "SupportedProviders": ["ProviderA", "ProviderB", "ProviderC"]
    }
}
```

## Features

### 1. **Automatic File Monitoring**

-   Checks for new files every 2 minutes (120 seconds)
-   Supports multiple file formats: CSV, TXT, JSON, XML
-   Configurable file patterns and directory paths

### 2. **Provider Detection**

-   Automatically detects provider from file name
-   Supports pattern matching (e.g., `ProviderA_transactions.csv`)
-   Falls back to "Unknown" if provider cannot be detected

### 3. **File Processing**

-   **CSV Files**: Parses comma-separated values
    -   Format: `TransactionId,Amount,Currency,TransactionDate,CustomerReference,Description`
-   **TXT Files**: Parses tab or pipe-delimited files
-   **JSON/XML**: Placeholder for future implementation

### 4. **Database Integration**

-   Creates `FileProcessingRecord` for tracking
-   Creates `ReconciliationRecord` for each transaction
-   Supports bulk insert for performance
-   Tracks processing status and metrics

### 5. **File Management**

-   **Successful**: Moves to `ProcessedDirectory` with timestamp
-   **Failed**: Moves to `FailedDirectory` with timestamp
-   Prevents reprocessing of duplicate files

### 6. **Error Handling**

-   Validates file size before processing
-   Checks file lock status
-   Retry mechanism for failed files
-   Comprehensive error logging

## Entities Created

### FileProcessingRecord

```csharp
- FileName, FilePath, ProviderName
- Status (Pending, Processing, Completed, Failed, Retrying, Skipped)
- ReceivedDate, ProcessingStartedDate, ProcessingCompletedDate
- RecordsProcessed, RecordsFailed, RetryCount
- ErrorMessage, ProcessedFilePath
```

### ReconciliationRecord

```csharp
- TransactionId, ProviderName, Amount, Currency
- TransactionDate, ReconciliationStatus
- CustomerReference, Description, AdditionalData
- ReconciledDate, ReconciledBy
```

## Usage

### 1. Run the Worker Service

```bash
cd src/PayHub.Reconciler.MainWorker
dotnet run
```

### 2. Drop Files

Place provider files in the `./FileDrops` directory:

```
./FileDrops/
  ├── ProviderA_20251221.csv
  ├── ProviderB_transactions.txt
  └── ProviderC_data.csv
```

### 3. Monitor Logs

The worker will:

-   Log when checking for files
-   Log each file being processed
-   Log success/failure with record counts
-   Log file movements to Processed/Failed directories

### 4. Check Database

Query the database to see processed records:

```sql
SELECT * FROM FileProcessingRecords ORDER BY ReceivedDate DESC;
SELECT * FROM ReconciliationRecords ORDER BY TransactionDate DESC;
```

## Sample CSV File Format

**File Name**: `ProviderA_20251221.csv`

```csv
TransactionId,Amount,Currency,TransactionDate,CustomerReference,Description
TXN001,1500.50,USD,2025-12-21T10:30:00Z,CUST001,Payment for Invoice #12345
TXN002,2750.75,USD,2025-12-21T11:45:00Z,CUST002,Subscription renewal
TXN003,500.00,EUR,2025-12-21T12:00:00Z,CUST003,Product purchase
```

## Database Migration

Run migrations to create the new tables:

```bash
cd src/PayHub.Reconciler.Infrastructure
dotnet ef migrations add AddFileWatcherEntities -s ../PayHub.Reconciler.Api
dotnet ef database update -s ../PayHub.Reconciler.Api
```

## Directory Structure

```
PayHub.Reconciler/
├── FileDrops/                    # Monitor directory
│   ├── Processed/                # Successfully processed files
│   ├── Failed/                   # Failed files
│   └── ProviderA_sample.csv      # Sample file
└── src/
    └── PayHub.Reconciler.MainWorker/
        ├── Worker.cs             # File watcher implementation
        └── appsettings.json      # Configuration
```

## Next Steps

1. **Create Database Migration**:

    ```bash
    dotnet ef migrations add AddFileWatcherEntities -s ../PayHub.Reconciler.Api
    dotnet ef database update -s ../PayHub.Reconciler.Api
    ```

2. **Test with Sample File**:

    - A sample CSV file has been created in `./FileDrops/ProviderA_sample.csv`
    - Start the worker and it will process it within 2 minutes

3. **Customize Providers**:

    - Update `SupportedProviders` in appsettings.json
    - Add provider-specific parsing logic in `FileProcessorService`

4. **Implement JSON/XML Parsing**:
    - Add provider-specific schemas
    - Implement `ProcessJsonFileAsync` and `ProcessXmlFileAsync` methods

## Configuration Options

| Option                 | Default                           | Description                                |
| ---------------------- | --------------------------------- | ------------------------------------------ |
| `MonitorDirectory`     | `./FileDrops`                     | Directory to monitor for new files         |
| `ProcessedDirectory`   | `./FileDrops/Processed`           | Where to move successfully processed files |
| `FailedDirectory`      | `./FileDrops/Failed`              | Where to move failed files                 |
| `CheckIntervalSeconds` | `120`                             | How often to check for files (2 minutes)   |
| `FilePatterns`         | `*.csv, *.txt, *.json, *.xml`     | File patterns to monitor                   |
| `MaxFileSizeMB`        | `100`                             | Maximum file size to process               |
| `Enabled`              | `true`                            | Enable/disable file watching               |
| `RetryAttempts`        | `3`                               | Number of retry attempts for failed files  |
| `RetryDelaySeconds`    | `30`                              | Delay between retry attempts               |
| `SupportedProviders`   | `ProviderA, ProviderB, ProviderC` | List of supported providers                |
