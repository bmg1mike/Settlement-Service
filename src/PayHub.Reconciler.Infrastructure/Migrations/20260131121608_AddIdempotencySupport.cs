using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayHub.Reconciler.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIdempotencySupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReconciliationExceptions_ReconciliationSessions_Reconciliat~",
                table: "ReconciliationExceptions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReversalRequests_PayHubTransactions_PayHubTransactionId",
                table: "ReversalRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ReversalRequests_ReconciliationSessions_ReconciliationSessi~",
                table: "ReversalRequests");

            migrationBuilder.AlterColumn<string>(
                name: "SenderAccount",
                table: "ReversalRequests",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<decimal>(
                name: "ReversalAmount",
                table: "ReversalRequests",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<int>(
                name: "RetryCount",
                table: "ReversalRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "ReversalRequests",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "ProcessingResponse",
                table: "ReversalRequests",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PayHubReference",
                table: "ReversalRequests",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<int>(
                name: "MaxRetries",
                table: "ReversalRequests",
                type: "integer",
                nullable: false,
                defaultValue: 3,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "ReversalRequests",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "TotalTransactionsPending",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "TotalTransactionsMismatched",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "TotalTransactionsMatched",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "TotalFailedReversals",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "TotalAutoReversals",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmountReversed",
                table: "ReconciliationSessions",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmountReconciled",
                table: "ReconciliationSessions",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmountPending",
                table: "ReconciliationSessions",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<string>(
                name: "SwitchName",
                table: "ReconciliationSessions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "SettlementReportFilePath",
                table: "ReconciliationSessions",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "SettlementReportAvailable",
                table: "ReconciliationSessions",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "SessionId",
                table: "ReconciliationSessions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "GLReportFilePath",
                table: "ReconciliationSessions",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "GLReportAvailable",
                table: "ReconciliationSessions",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "ExceptionNotes",
                table: "ReconciliationSessions",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "ReconciliationSessions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SettlementFileHash",
                table: "ReconciliationSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SwitchResponseCode",
                table: "ReconciliationExceptions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SwitchReference",
                table: "ReconciliationExceptions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SwitchName",
                table: "ReconciliationExceptions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RetryCount",
                table: "ReconciliationExceptions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "ResolvedBy",
                table: "ReconciliationExceptions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ResolutionNotes",
                table: "ReconciliationExceptions",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PayHubStatus",
                table: "ReconciliationExceptions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PayHubReference",
                table: "ReconciliationExceptions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ReconciliationExceptions",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "ReconciliationExceptions",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AddColumn<string>(
                name: "FileHash",
                table: "FileProcessingRecords",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "FileProcessingRecords",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ReversalRequests_PayHubReference",
                table: "ReversalRequests",
                column: "PayHubReference");

            migrationBuilder.CreateIndex(
                name: "IX_ReversalRequests_RequestedDate",
                table: "ReversalRequests",
                column: "RequestedDate");

            migrationBuilder.CreateIndex(
                name: "IX_ReversalRequests_Status",
                table: "ReversalRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ReversalRequests_Status_RetryCount",
                table: "ReversalRequests",
                columns: new[] { "Status", "RetryCount" });

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationSessions_SessionId",
                table: "ReconciliationSessions",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationSessions_SessionStartTime",
                table: "ReconciliationSessions",
                column: "SessionStartTime");

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationSessions_Status",
                table: "ReconciliationSessions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationSessions_SwitchName",
                table: "ReconciliationSessions",
                column: "SwitchName");

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationSessions_SwitchName_SessionId",
                table: "ReconciliationSessions",
                columns: new[] { "SwitchName", "SessionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationExceptions_ExceptionType",
                table: "ReconciliationExceptions",
                column: "ExceptionType");

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationExceptions_IdentifiedDate",
                table: "ReconciliationExceptions",
                column: "IdentifiedDate");

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationExceptions_PayHubReference",
                table: "ReconciliationExceptions",
                column: "PayHubReference");

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationExceptions_Status",
                table: "ReconciliationExceptions",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_ReconciliationExceptions_ReconciliationSessions_Reconciliat~",
                table: "ReconciliationExceptions",
                column: "ReconciliationSessionId",
                principalTable: "ReconciliationSessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReversalRequests_PayHubTransactions_PayHubTransactionId",
                table: "ReversalRequests",
                column: "PayHubTransactionId",
                principalTable: "PayHubTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReversalRequests_ReconciliationSessions_ReconciliationSessi~",
                table: "ReversalRequests",
                column: "ReconciliationSessionId",
                principalTable: "ReconciliationSessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReconciliationExceptions_ReconciliationSessions_Reconciliat~",
                table: "ReconciliationExceptions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReversalRequests_PayHubTransactions_PayHubTransactionId",
                table: "ReversalRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ReversalRequests_ReconciliationSessions_ReconciliationSessi~",
                table: "ReversalRequests");

            migrationBuilder.DropIndex(
                name: "IX_ReversalRequests_PayHubReference",
                table: "ReversalRequests");

            migrationBuilder.DropIndex(
                name: "IX_ReversalRequests_RequestedDate",
                table: "ReversalRequests");

            migrationBuilder.DropIndex(
                name: "IX_ReversalRequests_Status",
                table: "ReversalRequests");

            migrationBuilder.DropIndex(
                name: "IX_ReversalRequests_Status_RetryCount",
                table: "ReversalRequests");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationSessions_SessionId",
                table: "ReconciliationSessions");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationSessions_SessionStartTime",
                table: "ReconciliationSessions");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationSessions_Status",
                table: "ReconciliationSessions");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationSessions_SwitchName",
                table: "ReconciliationSessions");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationSessions_SwitchName_SessionId",
                table: "ReconciliationSessions");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationExceptions_ExceptionType",
                table: "ReconciliationExceptions");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationExceptions_IdentifiedDate",
                table: "ReconciliationExceptions");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationExceptions_PayHubReference",
                table: "ReconciliationExceptions");

            migrationBuilder.DropIndex(
                name: "IX_ReconciliationExceptions_Status",
                table: "ReconciliationExceptions");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "ReversalRequests");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "ReconciliationSessions");

            migrationBuilder.DropColumn(
                name: "SettlementFileHash",
                table: "ReconciliationSessions");

            migrationBuilder.DropColumn(
                name: "FileHash",
                table: "FileProcessingRecords");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "FileProcessingRecords");

            migrationBuilder.AlterColumn<string>(
                name: "SenderAccount",
                table: "ReversalRequests",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<decimal>(
                name: "ReversalAmount",
                table: "ReversalRequests",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "RetryCount",
                table: "ReversalRequests",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "ReversalRequests",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "ProcessingResponse",
                table: "ReversalRequests",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PayHubReference",
                table: "ReversalRequests",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<int>(
                name: "MaxRetries",
                table: "ReversalRequests",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 3);

            migrationBuilder.AlterColumn<int>(
                name: "TotalTransactionsPending",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TotalTransactionsMismatched",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TotalTransactionsMatched",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TotalFailedReversals",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TotalAutoReversals",
                table: "ReconciliationSessions",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmountReversed",
                table: "ReconciliationSessions",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmountReconciled",
                table: "ReconciliationSessions",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmountPending",
                table: "ReconciliationSessions",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "SwitchName",
                table: "ReconciliationSessions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "SettlementReportFilePath",
                table: "ReconciliationSessions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "SettlementReportAvailable",
                table: "ReconciliationSessions",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "SessionId",
                table: "ReconciliationSessions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "GLReportFilePath",
                table: "ReconciliationSessions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "GLReportAvailable",
                table: "ReconciliationSessions",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "ExceptionNotes",
                table: "ReconciliationSessions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SwitchResponseCode",
                table: "ReconciliationExceptions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SwitchReference",
                table: "ReconciliationExceptions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SwitchName",
                table: "ReconciliationExceptions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RetryCount",
                table: "ReconciliationExceptions",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "ResolvedBy",
                table: "ReconciliationExceptions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ResolutionNotes",
                table: "ReconciliationExceptions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PayHubStatus",
                table: "ReconciliationExceptions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PayHubReference",
                table: "ReconciliationExceptions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ReconciliationExceptions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "ReconciliationExceptions",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AddForeignKey(
                name: "FK_ReconciliationExceptions_ReconciliationSessions_Reconciliat~",
                table: "ReconciliationExceptions",
                column: "ReconciliationSessionId",
                principalTable: "ReconciliationSessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReversalRequests_PayHubTransactions_PayHubTransactionId",
                table: "ReversalRequests",
                column: "PayHubTransactionId",
                principalTable: "PayHubTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReversalRequests_ReconciliationSessions_ReconciliationSessi~",
                table: "ReversalRequests",
                column: "ReconciliationSessionId",
                principalTable: "ReconciliationSessions",
                principalColumn: "Id");
        }
    }
}
