using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayHub.Reconciler.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddReconciliationEntities : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FileProcessingRecords",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FileName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                FilePath = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                ProviderName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                ReceivedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ProcessingStartedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ProcessingCompletedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                RecordsProcessed = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                RecordsFailed = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                RetryCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                ErrorMessage = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                ProcessedFilePath = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DateModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeletedBy = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<string>(type: "text", nullable: true),
                ModifiedBy = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FileProcessingRecords", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ReconciliationRecords",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FileProcessingRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                TransactionId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ProviderName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                TransactionDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ReconciliationStatus = table.Column<int>(type: "integer", nullable: false),
                CustomerReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                AdditionalData = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                ReconciledDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ReconciledBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DateModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeletedBy = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<string>(type: "text", nullable: true),
                ModifiedBy = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReconciliationRecords", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ReconciliationSessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SwitchName = table.Column<string>(type: "text", nullable: false),
                SessionId = table.Column<string>(type: "text", nullable: false),
                SessionStartTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                SessionEndTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ReconciliationStartTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ReconciliationEndTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                TotalTransactionsExpected = table.Column<int>(type: "integer", nullable: false),
                TotalTransactionsMatched = table.Column<int>(type: "integer", nullable: false),
                TotalTransactionsMismatched = table.Column<int>(type: "integer", nullable: false),
                TotalTransactionsPending = table.Column<int>(type: "integer", nullable: false),
                TotalAutoReversals = table.Column<int>(type: "integer", nullable: false),
                TotalFailedReversals = table.Column<int>(type: "integer", nullable: false),
                SettlementReportFilePath = table.Column<string>(type: "text", nullable: true),
                GLReportFilePath = table.Column<string>(type: "text", nullable: true),
                SettlementReportAvailable = table.Column<bool>(type: "boolean", nullable: false),
                GLReportAvailable = table.Column<bool>(type: "boolean", nullable: false),
                ExceptionNotes = table.Column<string>(type: "text", nullable: true),
                TotalAmountReconciled = table.Column<decimal>(type: "numeric", nullable: false),
                TotalAmountPending = table.Column<decimal>(type: "numeric", nullable: false),
                TotalAmountReversed = table.Column<decimal>(type: "numeric", nullable: false),
                DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DateModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeletedBy = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<string>(type: "text", nullable: true),
                ModifiedBy = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReconciliationSessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DateModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeletedBy = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<string>(type: "text", nullable: true),
                ModifiedBy = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PayHubTransactions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TransactionTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                PayHubReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                SwitchName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                SwitchReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Channel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                SenderName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                SenderAccount = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                SenderInstitution = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                BeneficiaryAccount = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                BeneficiaryInstitution = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                PayHubStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                SwitchResponseCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                TransactionDatetime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                IsReversed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                ReversalStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                ReversalDatetime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                TotalDebit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                PrincipalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                TransactionFee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                VAT = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                OtherLevy1EMT = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                OtherLevy2 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                SessionId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                SwitchResponseCodeNarration = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                SendersBVN = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                CustomerId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                BranchCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                IsReconciled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                ReconciliationDescription = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                ReconciliationSessionId = table.Column<Guid>(type: "uuid", nullable: true),
                SettlementFileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                IsAutoReversed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                AutoReversalDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                GLEntryExists = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                GLValidationStatus = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                LastReconciliationAttempt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                ReconciliationAttemptCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                FileProcessingRecordId = table.Column<Guid>(type: "uuid", nullable: true),
                DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DateModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeletedBy = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<string>(type: "text", nullable: true),
                ModifiedBy = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PayHubTransactions", x => x.Id);
                table.ForeignKey(
                    name: "FK_PayHubTransactions_FileProcessingRecords_FileProcessingReco~",
                    column: x => x.FileProcessingRecordId,
                    principalTable: "FileProcessingRecords",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_PayHubTransactions_ReconciliationSessions_ReconciliationSes~",
                    column: x => x.ReconciliationSessionId,
                    principalTable: "ReconciliationSessions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "ReconciliationExceptions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ReconciliationSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                PayHubReference = table.Column<string>(type: "text", nullable: false),
                ExceptionType = table.Column<int>(type: "integer", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Amount = table.Column<decimal>(type: "numeric", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                IdentifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ResolvedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                ResolutionNotes = table.Column<string>(type: "text", nullable: true),
                ResolvedBy = table.Column<string>(type: "text", nullable: true),
                SwitchName = table.Column<string>(type: "text", nullable: true),
                SwitchReference = table.Column<string>(type: "text", nullable: true),
                PayHubStatus = table.Column<string>(type: "text", nullable: true),
                SwitchResponseCode = table.Column<string>(type: "text", nullable: true),
                RetryCount = table.Column<int>(type: "integer", nullable: false),
                LastRetryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DateModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeletedBy = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<string>(type: "text", nullable: true),
                ModifiedBy = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReconciliationExceptions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReconciliationExceptions_ReconciliationSessions_Reconciliat~",
                    column: x => x.ReconciliationSessionId,
                    principalTable: "ReconciliationSessions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReversalRequests",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PayHubTransactionId = table.Column<Guid>(type: "uuid", nullable: false),
                PayHubReference = table.Column<string>(type: "text", nullable: false),
                SenderAccount = table.Column<string>(type: "text", nullable: false),
                ReversalAmount = table.Column<decimal>(type: "numeric", nullable: false),
                Reason = table.Column<string>(type: "text", nullable: false),
                TriggerType = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                RequestedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ProcessedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                ProcessingResponse = table.Column<string>(type: "text", nullable: true),
                ReconciliationSessionId = table.Column<Guid>(type: "uuid", nullable: true),
                RetryCount = table.Column<int>(type: "integer", nullable: false),
                MaxRetries = table.Column<int>(type: "integer", nullable: false),
                LastRetryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DateModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeletedBy = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<string>(type: "text", nullable: true),
                ModifiedBy = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReversalRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReversalRequests_PayHubTransactions_PayHubTransactionId",
                    column: x => x.PayHubTransactionId,
                    principalTable: "PayHubTransactions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ReversalRequests_ReconciliationSessions_ReconciliationSessi~",
                    column: x => x.ReconciliationSessionId,
                    principalTable: "ReconciliationSessions",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_FileProcessingRecords_FileName",
            table: "FileProcessingRecords",
            column: "FileName");

        migrationBuilder.CreateIndex(
            name: "IX_FileProcessingRecords_ProviderName",
            table: "FileProcessingRecords",
            column: "ProviderName");

        migrationBuilder.CreateIndex(
            name: "IX_FileProcessingRecords_ReceivedDate",
            table: "FileProcessingRecords",
            column: "ReceivedDate");

        migrationBuilder.CreateIndex(
            name: "IX_FileProcessingRecords_Status",
            table: "FileProcessingRecords",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_BeneficiaryAccount",
            table: "PayHubTransactions",
            column: "BeneficiaryAccount");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_FileProcessingRecordId",
            table: "PayHubTransactions",
            column: "FileProcessingRecordId");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_IsDeleted",
            table: "PayHubTransactions",
            column: "IsDeleted");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_PayHubReference",
            table: "PayHubTransactions",
            column: "PayHubReference",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_PayHubStatus",
            table: "PayHubTransactions",
            column: "PayHubStatus");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_ReconciliationSessionId",
            table: "PayHubTransactions",
            column: "ReconciliationSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_SenderAccount",
            table: "PayHubTransactions",
            column: "SenderAccount");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_SessionId",
            table: "PayHubTransactions",
            column: "SessionId");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_SwitchName",
            table: "PayHubTransactions",
            column: "SwitchName");

        migrationBuilder.CreateIndex(
            name: "IX_PayHubTransactions_TransactionDatetime",
            table: "PayHubTransactions",
            column: "TransactionDatetime");

        migrationBuilder.CreateIndex(
            name: "IX_ReconciliationExceptions_ReconciliationSessionId",
            table: "ReconciliationExceptions",
            column: "ReconciliationSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_ReconciliationRecords_FileProcessingRecordId",
            table: "ReconciliationRecords",
            column: "FileProcessingRecordId");

        migrationBuilder.CreateIndex(
            name: "IX_ReconciliationRecords_ProviderName",
            table: "ReconciliationRecords",
            column: "ProviderName");

        migrationBuilder.CreateIndex(
            name: "IX_ReconciliationRecords_ReconciliationStatus",
            table: "ReconciliationRecords",
            column: "ReconciliationStatus");

        migrationBuilder.CreateIndex(
            name: "IX_ReconciliationRecords_TransactionDate",
            table: "ReconciliationRecords",
            column: "TransactionDate");

        migrationBuilder.CreateIndex(
            name: "IX_ReconciliationRecords_TransactionId",
            table: "ReconciliationRecords",
            column: "TransactionId");

        migrationBuilder.CreateIndex(
            name: "IX_ReconciliationRecords_TransactionId_ProviderName",
            table: "ReconciliationRecords",
            columns: new[] { "TransactionId", "ProviderName" },
            unique: true,
            filter: "\"IsDeleted\" = false");

        migrationBuilder.CreateIndex(
            name: "IX_ReversalRequests_PayHubTransactionId",
            table: "ReversalRequests",
            column: "PayHubTransactionId");

        migrationBuilder.CreateIndex(
            name: "IX_ReversalRequests_ReconciliationSessionId",
            table: "ReversalRequests",
            column: "ReconciliationSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ReconciliationExceptions");

        migrationBuilder.DropTable(
            name: "ReconciliationRecords");

        migrationBuilder.DropTable(
            name: "ReversalRequests");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "PayHubTransactions");

        migrationBuilder.DropTable(
            name: "FileProcessingRecords");

        migrationBuilder.DropTable(
            name: "ReconciliationSessions");
    }
}
