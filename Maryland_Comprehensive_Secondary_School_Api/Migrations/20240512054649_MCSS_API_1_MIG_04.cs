using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maryland_Comprehensive_Secondary_School_Api.Migrations
{
    /// <inheritdoc />
    public partial class MCSS_API_1_MIG_04 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Subject_Last_Update_time",
                table: "subjects",
                newName: "Subject_Last_Update_Time");

            migrationBuilder.RenameColumn(
                name: "Subject_Creation_time",
                table: "subjects",
                newName: "Subject_Creation_Time");

            migrationBuilder.RenameColumn(
                name: "Class_Last_Update_time",
                table: "class_Details",
                newName: "Class_Last_Update_Time");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Subject_Last_Update_Time",
                table: "subjects",
                newName: "Subject_Last_Update_time");

            migrationBuilder.RenameColumn(
                name: "Subject_Creation_Time",
                table: "subjects",
                newName: "Subject_Creation_time");

            migrationBuilder.RenameColumn(
                name: "Class_Last_Update_Time",
                table: "class_Details",
                newName: "Class_Last_Update_time");
        }
    }
}
