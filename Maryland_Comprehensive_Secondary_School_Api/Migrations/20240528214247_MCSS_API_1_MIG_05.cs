using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maryland_Comprehensive_Secondary_School_Api.Migrations
{
    /// <inheritdoc />
    public partial class MCSS_API_1_MIG_05 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_class_Term_Subject_Reports_teacher_Continuous_Assessment_Reports_TCAR_One_Id",
                table: "class_Term_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_department_Subject_Teachers_staff_To_Teacher_Id_Generators_Teacher_Id",
                table: "department_Subject_Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_statuses_ECC_Leader_Approval_Status_Id",
                table: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations");

            migrationBuilder.DropForeignKey(
                name: "FK_extraCurricular_Leadership_Assignments_statuses_Set_Representatives_Approval_Status_Id",
                table: "extraCurricular_Leadership_Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_statuses_SCAR_Partial_Activity_Status_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_One_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_class_Session_And_Terms_CST_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_statuses_School_Exam_Report_Partial_Activity_Status_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_One_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_class_Term_Subject_Reports_CTSR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_class_Term_Subject_Reports_CTSR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_statuses_SOCSTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_statuses_SOCTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_One_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_schools_owner_Assistant_Details_School_Owner_Id",
                table: "schools");

            migrationBuilder.DropForeignKey(
                name: "FK_staffs_schools_branch_School_Branch_Id",
                table: "staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_staffs_staff_Categories_Staff_Category_Id",
                table: "staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_student_Subject_Replacement_Requests_statuses_Admin_Approval_Status_Id",
                table: "student_Subject_Replacement_Requests");

            migrationBuilder.DropForeignKey(
                name: "FK_student_Subject_Replacement_Requests_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id_To_Remove",
                table: "student_Subject_Replacement_Requests");

            migrationBuilder.DropForeignKey(
                name: "FK_student_Subject_Withdrawal_Requests_statuses_Admin_Approval_Status_Id",
                table: "student_Subject_Withdrawal_Requests");

            migrationBuilder.DropForeignKey(
                name: "FK_student_To_Parent_Registrations_statuses_Parent_Approval_Status_Id",
                table: "student_To_Parent_Registrations");

            migrationBuilder.DropForeignKey(
                name: "FK_teacher_To_Stud_Class_And_Dept_Regs_staff_To_Teacher_Id_Generators_Teacher_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs");

            migrationBuilder.DropForeignKey(
                name: "FK_teacher_To_Stud_Class_And_Dept_Regs_statuses_Teacher_Approval_Status_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs");

            migrationBuilder.DropTable(
                name: "staff_To_Teacher_Id_Generators");

            migrationBuilder.DropIndex(
                name: "IX_teacher_To_Stud_Class_And_Dept_Regs_Teacher_Approval_Status_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs");

            migrationBuilder.DropIndex(
                name: "IX_student_To_Parent_Registrations_Parent_Approval_Status_Id",
                table: "student_To_Parent_Registrations");

            migrationBuilder.DropIndex(
                name: "IX_student_Subject_Withdrawal_Requests_Admin_Approval_Status_Id",
                table: "student_Subject_Withdrawal_Requests");

            migrationBuilder.DropIndex(
                name: "IX_student_Subject_Replacement_Requests_Admin_Approval_Status_Id",
                table: "student_Subject_Replacement_Requests");

            migrationBuilder.DropIndex(
                name: "IX_student_Subject_Replacement_Requests_TTSCDG_Id_To_Remove",
                table: "student_Subject_Replacement_Requests");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_SOCTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Five_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Four_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_One_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Three_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_CTSR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_CTSR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_SOCSTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Five_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Four_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Three_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Exam_Reports_STPR_Five_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Exam_Reports_STPR_Four_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Exam_Reports_STPR_One_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Exam_Reports_STPR_Three_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Exam_Reports_STPR_Two_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Continuous_Assessment_Reports_SCAR_Partial_Activity_Status_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_Five_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_Four_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_One_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_Three_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropIndex(
                name: "IX_extraCurricular_Leadership_Assignments_Set_Representatives_Approval_Status_Id",
                table: "extraCurricular_Leadership_Assignments");

            migrationBuilder.DropIndex(
                name: "IX_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_ECC_Leader_Approval_Status_Id",
                table: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations");

            migrationBuilder.DropIndex(
                name: "IX_class_Term_Subject_Reports_TCAR_One_Id",
                table: "class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "SOCTSR_Partial_Activity_Status_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "SOCTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "SOCTSR_Partial_Activity_Status_Last_Update_Time",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Five_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Five_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Four_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Four_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_One_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_One_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Three_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Three_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "SOCSTSR_Partial_Activity_Status_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "SOCSTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "SOCSTSR_Partial_Activity_Status_Last_Update_Time",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Five_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Five_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Four_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Four_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_One_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Three_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Three_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Five_Hi_De",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Five_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Four_Hi_De",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Four_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_One_Hi_De",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_One_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Three_Hi_De",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Three_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Two_Hi_De",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Two_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "School_Exam_Report_Partial_Activity_Status_Last_Update_Time",
                table: "school_Exam_Reports");

            migrationBuilder.DropColumn(
                name: "SCAR_Partial_Activity_Status_Hi_De",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "SCAR_Partial_Activity_Status_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "SCAR_Partial_Activity_Status_Last_Update_Time",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Five_Hi_De",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Five_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Four_Hi_De",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Four_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_One_Hi_De",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_One_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Three_Hi_De",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "STPR_Three_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropColumn(
                name: "Manager_Creation_Date",
                table: "manager_Details");

            migrationBuilder.DropColumn(
                name: "ECC_Co_Student_Leader_Hi_De",
                table: "extraCurricular_Leadership_Assignments");

            migrationBuilder.DropColumn(
                name: "ECC_Co_Student_Leader_Id",
                table: "extraCurricular_Leadership_Assignments");

            migrationBuilder.DropColumn(
                name: "ECC_Student_Leader_Hi_De",
                table: "extraCurricular_Leadership_Assignments");

            migrationBuilder.DropColumn(
                name: "ECC_Student_Leader_Id",
                table: "extraCurricular_Leadership_Assignments");

            migrationBuilder.RenameColumn(
                name: "Student_Register_Date",
                table: "students",
                newName: "Student_Creation_Date");

            migrationBuilder.RenameColumn(
                name: "Staff_Registeration_Date",
                table: "staffs",
                newName: "Staff_Creation_Time");

            migrationBuilder.RenameColumn(
                name: "STPR_Two_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                newName: "RSP_Id");

            migrationBuilder.RenameColumn(
                name: "STPR_Two_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports",
                newName: "RSP_Hi_De");

            migrationBuilder.RenameIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Two_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                newName: "IX_school_Overall_Class_Term_Subject_Reports_RSP_Id");

            migrationBuilder.RenameColumn(
                name: "STPR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                newName: "RSP_Id");

            migrationBuilder.RenameColumn(
                name: "STPR_Two_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                newName: "RSP_Hi_De");

            migrationBuilder.RenameIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                newName: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_RSP_Id");

            migrationBuilder.RenameColumn(
                name: "School_Exam_Report_Partial_Activity_Status_Id",
                table: "school_Exam_Reports",
                newName: "RSP_Id");

            migrationBuilder.RenameColumn(
                name: "School_Exam_Report_Partial_Activity_Status_Hi_De",
                table: "school_Exam_Reports",
                newName: "RSP_Hi_De");

            migrationBuilder.RenameIndex(
                name: "IX_school_Exam_Reports_School_Exam_Report_Partial_Activity_Status_Id",
                table: "school_Exam_Reports",
                newName: "IX_school_Exam_Reports_RSP_Id");

            migrationBuilder.RenameColumn(
                name: "STPR_Two_Id",
                table: "school_Continuous_Assessment_Reports",
                newName: "RSP_Id");

            migrationBuilder.RenameColumn(
                name: "STPR_Two_Hi_De",
                table: "school_Continuous_Assessment_Reports",
                newName: "RSP_Hi_De");

            migrationBuilder.RenameIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_Two_Id",
                table: "school_Continuous_Assessment_Reports",
                newName: "IX_school_Continuous_Assessment_Reports_RSP_Id");

            migrationBuilder.RenameColumn(
                name: "Parent_Register_Date",
                table: "parents",
                newName: "Parent_Creation_Date");

            migrationBuilder.RenameColumn(
                name: "Owner_Registration_Date",
                table: "owner_Details",
                newName: "Owner_Creation_Date");

            migrationBuilder.RenameColumn(
                name: "Owner_Other_Occupation",
                table: "owner_Details",
                newName: "Owner_Other_Occupations");

            migrationBuilder.RenameColumn(
                name: "Manager_Register_Date",
                table: "manager_Details",
                newName: "Manager_Last_Update_Time");

            migrationBuilder.RenameColumn(
                name: "Manager_Last_Update_Occur_Time",
                table: "manager_Details",
                newName: "Manager_Creation_Time");

            migrationBuilder.AddColumn<string>(
                name: "Student_Tribe_Or_Clan",
                table: "students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Staff_Tribe_Or_Clan",
                table: "staffs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Registered_Parent_Students",
                columns: table => new
                {
                    RPS_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "210, 1"),
                    RPS_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RPS_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Four_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Four_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Four_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Four_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Five_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Five_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Five_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Five_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RPS_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RPS_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registered_Parent_Students", x => x.RPS_Id);
                    table.ForeignKey(
                        name: "FK_Registered_Parent_Students_parents_Parent_Id",
                        column: x => x.Parent_Id,
                        principalTable: "parents",
                        principalColumn: "Parent_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Registered_Parent_Students_student_To_Parent_Registrations_STPR_Five_Id",
                        column: x => x.STPR_Five_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Registered_Parent_Students_students_Student_Five_Id",
                        column: x => x.Student_Five_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Registered_Student_Parents",
                columns: table => new
                {
                    RSP_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "215, 1"),
                    RSP_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RSP_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Four_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Four_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_Four_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_Four_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Five_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Five_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_Five_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_Five_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RSP_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RSP_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registered_Student_Parents", x => x.RSP_Id);
                    table.ForeignKey(
                        name: "FK_Registered_Student_Parents_parents_Parent_Five_Id",
                        column: x => x.Parent_Five_Id,
                        principalTable: "parents",
                        principalColumn: "Parent_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Registered_Student_Parents_student_To_Parent_Registrations_STPR_Five_Id",
                        column: x => x.STPR_Five_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Registered_Student_Parents_students_Student_Id",
                        column: x => x.Student_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_To_Principal_Id_Generations",
                columns: table => new
                {
                    Principal_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "225, 1"),
                    Principal_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Principal_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Id = table.Column<long>(type: "bigint", nullable: false),
                    Staff_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Principal_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Principal_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Principal_Motivation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Principal_Note_To_The_World = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Id = table.Column<long>(type: "bigint", nullable: false),
                    School_Branch_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_To_Principal_Id_Generations", x => x.Principal_Id);
                    table.ForeignKey(
                        name: "FK_staff_To_Principal_Id_Generations_schools_branch_School_Branch_Id",
                        column: x => x.School_Branch_Id,
                        principalTable: "schools_branch",
                        principalColumn: "School_Branch_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_staff_To_Principal_Id_Generations_staffs_Staff_Id",
                        column: x => x.Staff_Id,
                        principalTable: "staffs",
                        principalColumn: "Staff_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_To_Teacher_Id_Generations",
                columns: table => new
                {
                    Teacher_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "140, 1"),
                    Teacher_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Teacher_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Id = table.Column<long>(type: "bigint", nullable: false),
                    Teacher_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Teacher_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_To_Teacher_Id_Generations", x => x.Teacher_Id);
                    table.ForeignKey(
                        name: "FK_staff_To_Teacher_Id_Generations_staffs_Staff_Id",
                        column: x => x.Staff_Id,
                        principalTable: "staffs",
                        principalColumn: "Staff_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_To_Vice_Principal_Id_Generations",
                columns: table => new
                {
                    Vice_Principal_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "225, 1"),
                    Vice_Principal_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Vice_Principal_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Id = table.Column<long>(type: "bigint", nullable: false),
                    Staff_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Vice_Principal_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vice_Principal_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vice_Principal_Motivation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Vice_Principal_Note_To_The_World = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Id = table.Column<long>(type: "bigint", nullable: false),
                    School_Branch_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_To_Vice_Principal_Id_Generations", x => x.Vice_Principal_Id);
                    table.ForeignKey(
                        name: "FK_staff_To_Vice_Principal_Id_Generations_schools_branch_School_Branch_Id",
                        column: x => x.School_Branch_Id,
                        principalTable: "schools_branch",
                        principalColumn: "School_Branch_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_staff_To_Vice_Principal_Id_Generations_staffs_Staff_Id",
                        column: x => x.Staff_Id,
                        principalTable: "staffs",
                        principalColumn: "Staff_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_schools_School_Owner_Assistant_Id",
                table: "schools",
                column: "School_Owner_Assistant_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Registered_Parent_Students_Parent_Id",
                table: "Registered_Parent_Students",
                column: "Parent_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Registered_Parent_Students_STPR_Five_Id",
                table: "Registered_Parent_Students",
                column: "STPR_Five_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Registered_Parent_Students_Student_Five_Id",
                table: "Registered_Parent_Students",
                column: "Student_Five_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Registered_Student_Parents_Parent_Five_Id",
                table: "Registered_Student_Parents",
                column: "Parent_Five_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Registered_Student_Parents_STPR_Five_Id",
                table: "Registered_Student_Parents",
                column: "STPR_Five_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Registered_Student_Parents_Student_Id",
                table: "Registered_Student_Parents",
                column: "Student_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_To_Principal_Id_Generations_School_Branch_Id",
                table: "staff_To_Principal_Id_Generations",
                column: "School_Branch_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_To_Principal_Id_Generations_Staff_Id",
                table: "staff_To_Principal_Id_Generations",
                column: "Staff_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_To_Teacher_Id_Generations_Staff_Id",
                table: "staff_To_Teacher_Id_Generations",
                column: "Staff_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_To_Vice_Principal_Id_Generations_School_Branch_Id",
                table: "staff_To_Vice_Principal_Id_Generations",
                column: "School_Branch_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_To_Vice_Principal_Id_Generations_Staff_Id",
                table: "staff_To_Vice_Principal_Id_Generations",
                column: "Staff_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_department_Subject_Teachers_staff_To_Teacher_Id_Generations_Teacher_Id",
                table: "department_Subject_Teachers",
                column: "Teacher_Id",
                principalTable: "staff_To_Teacher_Id_Generations",
                principalColumn: "Teacher_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_extraCurricular_Leadership_Assignments_staff_Id_To_Ecc_Co_Leader_Id_Generations_ECC_Co_Leader_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "ECC_Co_Leader_Id",
                principalTable: "staff_Id_To_Ecc_Co_Leader_Id_Generations",
                principalColumn: "ECC_Co_Leader_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_extraCurricular_Leadership_Assignments_student_Id_To_Ecc_Leader_Id_Generations_ECC_Leader_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "ECC_Leader_Id",
                principalTable: "student_Id_To_Ecc_Leader_Id_Generations",
                principalColumn: "ECC_Leader_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_Registered_Student_Parents_RSP_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "RSP_Id",
                principalTable: "Registered_Student_Parents",
                principalColumn: "RSP_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_Registered_Student_Parents_RSP_Id",
                table: "school_Exam_Reports",
                column: "RSP_Id",
                principalTable: "Registered_Student_Parents",
                principalColumn: "RSP_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_class_Session_And_Terms_CST_Id",
                table: "school_Exam_Reports",
                column: "CST_Id",
                principalTable: "class_Session_And_Terms",
                principalColumn: "CST_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_Registered_Student_Parents_RSP_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "RSP_Id",
                principalTable: "Registered_Student_Parents",
                principalColumn: "RSP_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_Registered_Student_Parents_RSP_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "RSP_Id",
                principalTable: "Registered_Student_Parents",
                principalColumn: "RSP_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_schools_owner_Assistant_Details_School_Owner_Assistant_Id",
                table: "schools",
                column: "School_Owner_Assistant_Id",
                principalTable: "owner_Assistant_Details",
                principalColumn: "Owner_Assistant_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_staffs_schools_branch_School_Branch_Id",
                table: "staffs",
                column: "School_Branch_Id",
                principalTable: "schools_branch",
                principalColumn: "School_Branch_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_staffs_staff_Categories_Staff_Category_Id",
                table: "staffs",
                column: "Staff_Category_Id",
                principalTable: "staff_Categories",
                principalColumn: "Staff_Category_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_teacher_To_Stud_Class_And_Dept_Regs_staff_To_Teacher_Id_Generations_Teacher_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs",
                column: "Teacher_Id",
                principalTable: "staff_To_Teacher_Id_Generations",
                principalColumn: "Teacher_Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_department_Subject_Teachers_staff_To_Teacher_Id_Generations_Teacher_Id",
                table: "department_Subject_Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_extraCurricular_Leadership_Assignments_staff_Id_To_Ecc_Co_Leader_Id_Generations_ECC_Co_Leader_Id",
                table: "extraCurricular_Leadership_Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_extraCurricular_Leadership_Assignments_student_Id_To_Ecc_Leader_Id_Generations_ECC_Leader_Id",
                table: "extraCurricular_Leadership_Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_Registered_Student_Parents_RSP_Id",
                table: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_Registered_Student_Parents_RSP_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Exam_Reports_class_Session_And_Terms_CST_Id",
                table: "school_Exam_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_Registered_Student_Parents_RSP_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_Registered_Student_Parents_RSP_Id",
                table: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_schools_owner_Assistant_Details_School_Owner_Assistant_Id",
                table: "schools");

            migrationBuilder.DropForeignKey(
                name: "FK_staffs_schools_branch_School_Branch_Id",
                table: "staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_staffs_staff_Categories_Staff_Category_Id",
                table: "staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_teacher_To_Stud_Class_And_Dept_Regs_staff_To_Teacher_Id_Generations_Teacher_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs");

            migrationBuilder.DropTable(
                name: "Registered_Parent_Students");

            migrationBuilder.DropTable(
                name: "Registered_Student_Parents");

            migrationBuilder.DropTable(
                name: "staff_To_Principal_Id_Generations");

            migrationBuilder.DropTable(
                name: "staff_To_Teacher_Id_Generations");

            migrationBuilder.DropTable(
                name: "staff_To_Vice_Principal_Id_Generations");

            migrationBuilder.DropIndex(
                name: "IX_schools_School_Owner_Assistant_Id",
                table: "schools");

            migrationBuilder.DropColumn(
                name: "Student_Tribe_Or_Clan",
                table: "students");

            migrationBuilder.DropColumn(
                name: "Staff_Tribe_Or_Clan",
                table: "staffs");

            migrationBuilder.RenameColumn(
                name: "Student_Creation_Date",
                table: "students",
                newName: "Student_Register_Date");

            migrationBuilder.RenameColumn(
                name: "Staff_Creation_Time",
                table: "staffs",
                newName: "Staff_Registeration_Date");

            migrationBuilder.RenameColumn(
                name: "RSP_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                newName: "STPR_Two_Id");

            migrationBuilder.RenameColumn(
                name: "RSP_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports",
                newName: "STPR_Two_Hi_De");

            migrationBuilder.RenameIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_RSP_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                newName: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Two_Id");

            migrationBuilder.RenameColumn(
                name: "RSP_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                newName: "STPR_Two_Id");

            migrationBuilder.RenameColumn(
                name: "RSP_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                newName: "STPR_Two_Hi_De");

            migrationBuilder.RenameIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_RSP_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                newName: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Two_Id");

            migrationBuilder.RenameColumn(
                name: "RSP_Id",
                table: "school_Exam_Reports",
                newName: "School_Exam_Report_Partial_Activity_Status_Id");

            migrationBuilder.RenameColumn(
                name: "RSP_Hi_De",
                table: "school_Exam_Reports",
                newName: "School_Exam_Report_Partial_Activity_Status_Hi_De");

            migrationBuilder.RenameIndex(
                name: "IX_school_Exam_Reports_RSP_Id",
                table: "school_Exam_Reports",
                newName: "IX_school_Exam_Reports_School_Exam_Report_Partial_Activity_Status_Id");

            migrationBuilder.RenameColumn(
                name: "RSP_Id",
                table: "school_Continuous_Assessment_Reports",
                newName: "STPR_Two_Id");

            migrationBuilder.RenameColumn(
                name: "RSP_Hi_De",
                table: "school_Continuous_Assessment_Reports",
                newName: "STPR_Two_Hi_De");

            migrationBuilder.RenameIndex(
                name: "IX_school_Continuous_Assessment_Reports_RSP_Id",
                table: "school_Continuous_Assessment_Reports",
                newName: "IX_school_Continuous_Assessment_Reports_STPR_Two_Id");

            migrationBuilder.RenameColumn(
                name: "Parent_Creation_Date",
                table: "parents",
                newName: "Parent_Register_Date");

            migrationBuilder.RenameColumn(
                name: "Owner_Other_Occupations",
                table: "owner_Details",
                newName: "Owner_Other_Occupation");

            migrationBuilder.RenameColumn(
                name: "Owner_Creation_Date",
                table: "owner_Details",
                newName: "Owner_Registration_Date");

            migrationBuilder.RenameColumn(
                name: "Manager_Last_Update_Time",
                table: "manager_Details",
                newName: "Manager_Register_Date");

            migrationBuilder.RenameColumn(
                name: "Manager_Creation_Time",
                table: "manager_Details",
                newName: "Manager_Last_Update_Occur_Time");

            migrationBuilder.AddColumn<Guid>(
                name: "SOCTSR_Partial_Activity_Status_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "SOCTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "SOCTSR_Partial_Activity_Status_Last_Update_Time",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Five_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Five_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Four_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Four_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_One_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_One_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Three_Hi_De",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Three_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "SOCSTSR_Partial_Activity_Status_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "SOCSTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "SOCSTSR_Partial_Activity_Status_Last_Update_Time",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Five_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Five_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Four_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Four_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_One_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Three_Hi_De",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Three_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Five_Hi_De",
                table: "school_Exam_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Five_Id",
                table: "school_Exam_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Four_Hi_De",
                table: "school_Exam_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Four_Id",
                table: "school_Exam_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_One_Hi_De",
                table: "school_Exam_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_One_Id",
                table: "school_Exam_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Three_Hi_De",
                table: "school_Exam_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Three_Id",
                table: "school_Exam_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Two_Hi_De",
                table: "school_Exam_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Two_Id",
                table: "school_Exam_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "School_Exam_Report_Partial_Activity_Status_Last_Update_Time",
                table: "school_Exam_Reports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "SCAR_Partial_Activity_Status_Hi_De",
                table: "school_Continuous_Assessment_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "SCAR_Partial_Activity_Status_Id",
                table: "school_Continuous_Assessment_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "SCAR_Partial_Activity_Status_Last_Update_Time",
                table: "school_Continuous_Assessment_Reports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Five_Hi_De",
                table: "school_Continuous_Assessment_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Five_Id",
                table: "school_Continuous_Assessment_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Four_Hi_De",
                table: "school_Continuous_Assessment_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Four_Id",
                table: "school_Continuous_Assessment_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_One_Hi_De",
                table: "school_Continuous_Assessment_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_One_Id",
                table: "school_Continuous_Assessment_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "STPR_Three_Hi_De",
                table: "school_Continuous_Assessment_Reports",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "STPR_Three_Id",
                table: "school_Continuous_Assessment_Reports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "Manager_Creation_Date",
                table: "manager_Details",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "ECC_Co_Student_Leader_Hi_De",
                table: "extraCurricular_Leadership_Assignments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "ECC_Co_Student_Leader_Id",
                table: "extraCurricular_Leadership_Assignments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<Guid>(
                name: "ECC_Student_Leader_Hi_De",
                table: "extraCurricular_Leadership_Assignments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "ECC_Student_Leader_Id",
                table: "extraCurricular_Leadership_Assignments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "staff_To_Teacher_Id_Generators",
                columns: table => new
                {
                    Teacher_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "140, 1"),
                    Staff_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Id = table.Column<long>(type: "bigint", nullable: false),
                    Teacher_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Teacher_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Teacher_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Teacher_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_To_Teacher_Id_Generators", x => x.Teacher_Id);
                    table.ForeignKey(
                        name: "FK_staff_To_Teacher_Id_Generators_staffs_Staff_Id",
                        column: x => x.Staff_Id,
                        principalTable: "staffs",
                        principalColumn: "Staff_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_teacher_To_Stud_Class_And_Dept_Regs_Teacher_Approval_Status_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs",
                column: "Teacher_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_To_Parent_Registrations_Parent_Approval_Status_Id",
                table: "student_To_Parent_Registrations",
                column: "Parent_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Withdrawal_Requests_Admin_Approval_Status_Id",
                table: "student_Subject_Withdrawal_Requests",
                column: "Admin_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Replacement_Requests_Admin_Approval_Status_Id",
                table: "student_Subject_Replacement_Requests",
                column: "Admin_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Replacement_Requests_TTSCDG_Id_To_Remove",
                table: "student_Subject_Replacement_Requests",
                column: "TTSCDG_Id_To_Remove");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_SOCTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "SOCTSR_Partial_Activity_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Five_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_Five_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Four_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_Four_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_One_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_One_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Three_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_Three_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_CTSR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "CTSR_One_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_CTSR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "CTSR_Two_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_SOCSTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "SOCSTSR_Partial_Activity_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Five_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_Five_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Four_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_Four_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_One_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Three_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_Three_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Exam_Reports_STPR_Five_Id",
                table: "school_Exam_Reports",
                column: "STPR_Five_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Exam_Reports_STPR_Four_Id",
                table: "school_Exam_Reports",
                column: "STPR_Four_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Exam_Reports_STPR_One_Id",
                table: "school_Exam_Reports",
                column: "STPR_One_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Exam_Reports_STPR_Three_Id",
                table: "school_Exam_Reports",
                column: "STPR_Three_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Exam_Reports_STPR_Two_Id",
                table: "school_Exam_Reports",
                column: "STPR_Two_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Continuous_Assessment_Reports_SCAR_Partial_Activity_Status_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "SCAR_Partial_Activity_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_Five_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_Five_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_Four_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_Four_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_One_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_One_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Continuous_Assessment_Reports_STPR_Three_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_Three_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leadership_Assignments_Set_Representatives_Approval_Status_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "Set_Representatives_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_ECC_Leader_Approval_Status_Id",
                table: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                column: "ECC_Leader_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_TCAR_One_Id",
                table: "class_Term_Subject_Reports",
                column: "TCAR_One_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_To_Teacher_Id_Generators_Staff_Id",
                table: "staff_To_Teacher_Id_Generators",
                column: "Staff_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_class_Term_Subject_Reports_teacher_Continuous_Assessment_Reports_TCAR_One_Id",
                table: "class_Term_Subject_Reports",
                column: "TCAR_One_Id",
                principalTable: "teacher_Continuous_Assessment_Reports",
                principalColumn: "TCAR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_department_Subject_Teachers_staff_To_Teacher_Id_Generators_Teacher_Id",
                table: "department_Subject_Teachers",
                column: "Teacher_Id",
                principalTable: "staff_To_Teacher_Id_Generators",
                principalColumn: "Teacher_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_statuses_ECC_Leader_Approval_Status_Id",
                table: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                column: "ECC_Leader_Approval_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_extraCurricular_Leadership_Assignments_statuses_Set_Representatives_Approval_Status_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "Set_Representatives_Approval_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_statuses_SCAR_Partial_Activity_Status_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "SCAR_Partial_Activity_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_Five_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_Four_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_One_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_One_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_Three_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_Two_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_class_Session_And_Terms_CST_Id",
                table: "school_Exam_Reports",
                column: "CST_Id",
                principalTable: "class_Session_And_Terms",
                principalColumn: "CST_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_statuses_School_Exam_Report_Partial_Activity_Status_Id",
                table: "school_Exam_Reports",
                column: "School_Exam_Report_Partial_Activity_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                table: "school_Exam_Reports",
                column: "STPR_Five_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                table: "school_Exam_Reports",
                column: "STPR_Four_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_One_Id",
                table: "school_Exam_Reports",
                column: "STPR_One_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                table: "school_Exam_Reports",
                column: "STPR_Three_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                table: "school_Exam_Reports",
                column: "STPR_Two_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_class_Term_Subject_Reports_CTSR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "CTSR_One_Id",
                principalTable: "class_Term_Subject_Reports",
                principalColumn: "CTSR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_class_Term_Subject_Reports_CTSR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "CTSR_Two_Id",
                principalTable: "class_Term_Subject_Reports",
                principalColumn: "CTSR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_statuses_SOCSTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "SOCSTSR_Partial_Activity_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_Five_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_Four_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_One_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_Three_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_Two_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_statuses_SOCTSR_Partial_Activity_Status_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "SOCTSR_Partial_Activity_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_Five_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_Four_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_One_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_One_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_Three_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_Two_Id",
                principalTable: "student_To_Parent_Registrations",
                principalColumn: "STPR_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_schools_owner_Assistant_Details_School_Owner_Id",
                table: "schools",
                column: "School_Owner_Id",
                principalTable: "owner_Assistant_Details",
                principalColumn: "Owner_Assistant_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_staffs_schools_branch_School_Branch_Id",
                table: "staffs",
                column: "School_Branch_Id",
                principalTable: "schools_branch",
                principalColumn: "School_Branch_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_staffs_staff_Categories_Staff_Category_Id",
                table: "staffs",
                column: "Staff_Category_Id",
                principalTable: "staff_Categories",
                principalColumn: "Staff_Category_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_student_Subject_Replacement_Requests_statuses_Admin_Approval_Status_Id",
                table: "student_Subject_Replacement_Requests",
                column: "Admin_Approval_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_student_Subject_Replacement_Requests_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id_To_Remove",
                table: "student_Subject_Replacement_Requests",
                column: "TTSCDG_Id_To_Remove",
                principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                principalColumn: "TTSCDG_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_student_Subject_Withdrawal_Requests_statuses_Admin_Approval_Status_Id",
                table: "student_Subject_Withdrawal_Requests",
                column: "Admin_Approval_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_student_To_Parent_Registrations_statuses_Parent_Approval_Status_Id",
                table: "student_To_Parent_Registrations",
                column: "Parent_Approval_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_teacher_To_Stud_Class_And_Dept_Regs_staff_To_Teacher_Id_Generators_Teacher_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs",
                column: "Teacher_Id",
                principalTable: "staff_To_Teacher_Id_Generators",
                principalColumn: "Teacher_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_teacher_To_Stud_Class_And_Dept_Regs_statuses_Teacher_Approval_Status_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs",
                column: "Teacher_Approval_Status_Id",
                principalTable: "statuses",
                principalColumn: "Status_Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
