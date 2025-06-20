using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserService.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarePlanBloodGlucoses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Schedule_MorningBefore = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_MorningAfter = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_NoonBefore = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_NoonAfter = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_AfternoonBefore = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_AfternoonAfter = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_BeforeSleep = table.Column<bool>(type: "boolean", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: false),
                    AiGeneratedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarePlanBloodGlucoses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Gender = table.Column<int>(type: "integer", nullable: false),
                    DiabetesType = table.Column<int>(type: "integer", nullable: false),
                    DiagnosisInfo_Year = table.Column<int>(type: "integer", nullable: false),
                    DiagnosisInfo_DiagnosisRecency = table.Column<int>(type: "integer", nullable: false),
                    DiabetesCondition_DiabetesType = table.Column<int>(type: "integer", nullable: false),
                    DiabetesCondition_Type2TreatmentMethod = table.Column<int>(type: "integer", nullable: true),
                    DiabetesCondition_ControlLevel = table.Column<int>(type: "integer", nullable: true),
                    DiabetesCondition_InsulinFrequency = table.Column<int>(type: "integer", nullable: true),
                    DiabetesCondition_HasComplications = table.Column<bool>(type: "boolean", nullable: false),
                    DiabetesCondition_Complications = table.Column<string>(type: "jsonb", nullable: false),
                    DiabetesCondition_OtherComplicationDescription = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    DiabetesCondition_ExerciseFrequency = table.Column<int>(type: "integer", nullable: true),
                    DiabetesCondition_EatingHabit = table.Column<int>(type: "integer", nullable: true),
                    DiabetesCondition_UsesAlcoholOrTobacco = table.Column<bool>(type: "boolean", nullable: true),
                    CarePlanBloodGlucoseId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientProfiles_CarePlanBloodGlucoses_CarePlanBloodGlucoseId",
                        column: x => x.CarePlanBloodGlucoseId,
                        principalTable: "CarePlanBloodGlucoses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HealthRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecordType = table.Column<int>(type: "integer", nullable: false),
                    RecordValue = table.Column<string>(type: "jsonb", nullable: false),
                    MeasuredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PersonNote = table.Column<string>(type: "text", nullable: true),
                    AssistantNote = table.Column<string>(type: "text", nullable: true),
                    PatientProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthRecords_PatientProfiles_PatientId",
                        column: x => x.PatientId,
                        principalTable: "PatientProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HealthRecords_PatientProfiles_PatientProfileId",
                        column: x => x.PatientProfileId,
                        principalTable: "PatientProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_HealthRecords_PatientId",
                table: "HealthRecords",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthRecords_PatientProfileId",
                table: "HealthRecords",
                column: "PatientProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientProfiles_CarePlanBloodGlucoseId",
                table: "PatientProfiles",
                column: "CarePlanBloodGlucoseId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientProfiles_UserId",
                table: "PatientProfiles",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HealthRecords");

            migrationBuilder.DropTable(
                name: "PatientProfiles");

            migrationBuilder.DropTable(
                name: "CarePlanBloodGlucoses");
        }
    }
}
