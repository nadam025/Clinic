using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinic.Migrations
{
    /// <inheritdoc />
    public partial class doctor_specialize_patient_relation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SpecializateCode",
                table: "Patients",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "dept_id",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "spec_id",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Specializations",
                columns: table => new
                {
                    Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    spec_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    specialize_Pic = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    spec_DoctorName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specializations", x => x.Code);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_SpecializateCode",
                table: "Patients",
                column: "SpecializateCode");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_spec_id",
                table: "Doctors",
                column: "spec_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Specializations_spec_id",
                table: "Doctors",
                column: "spec_id",
                principalTable: "Specializations",
                principalColumn: "Code",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Patients_Specializations_SpecializateCode",
                table: "Patients",
                column: "SpecializateCode",
                principalTable: "Specializations",
                principalColumn: "Code",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Specializations_spec_id",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_Patients_Specializations_SpecializateCode",
                table: "Patients");

            migrationBuilder.DropTable(
                name: "Specializations");

            migrationBuilder.DropIndex(
                name: "IX_Patients_SpecializateCode",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_spec_id",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "SpecializateCode",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "dept_id",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "spec_id",
                table: "Doctors");
        }
    }
}
