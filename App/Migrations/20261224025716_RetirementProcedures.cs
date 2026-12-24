using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Migrations
{
    /// <inheritdoc />
    public partial class RetirementProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiscardedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RetirementSubjects",
                columns: table => new
                {
                    OriginUnitId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RetirementSubjects", x => x.OriginUnitId);
                    table.ForeignKey(
                        name: "FK_RetirementSubjects_DueDateUnits_OriginUnitId",
                        column: x => x.OriginUnitId,
                        principalTable: "DueDateUnits",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Procedures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcedureCode = table.Column<short>(type: "smallint", nullable: false),
                    RetirementSubjectId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Procedures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Procedures_RetirementSubjects_RetirementSubjectId",
                        column: x => x.RetirementSubjectId,
                        principalTable: "RetirementSubjects",
                        principalColumn: "OriginUnitId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Specifications",
                columns: table => new
                {
                    RetirementSubjectId = table.Column<int>(type: "int", nullable: false),
                    TargetUnitId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specifications", x => x.RetirementSubjectId);
                    table.ForeignKey(
                        name: "FK_Specifications_RetirementSubjects_RetirementSubjectId",
                        column: x => x.RetirementSubjectId,
                        principalTable: "RetirementSubjects",
                        principalColumn: "OriginUnitId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Specifications_TargetUnits_TargetUnitId",
                        column: x => x.TargetUnitId,
                        principalTable: "TargetUnits",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProcedureDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProcedureId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcedureDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcedureDocuments_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcedureDocuments_Procedures_ProcedureId",
                        column: x => x.ProcedureId,
                        principalTable: "Procedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Documents_DocumentCode",
                table: "Documents",
                column: "DocumentCode",
                unique: true,
                filter: "[DiscardedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProcedureDocuments_DocumentId",
                table: "ProcedureDocuments",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcedureDocuments_ProcedureId",
                table: "ProcedureDocuments",
                column: "ProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_RetirementSubjectId",
                table: "Procedures",
                column: "RetirementSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Specifications_TargetUnitId",
                table: "Specifications",
                column: "TargetUnitId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcedureDocuments");

            migrationBuilder.DropTable(
                name: "Specifications");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "Procedures");

            migrationBuilder.DropTable(
                name: "RetirementSubjects");
        }
    }
}
