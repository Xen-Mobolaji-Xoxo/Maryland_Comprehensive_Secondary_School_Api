using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maryland_Comprehensive_Secondary_School_Api.Migrations
{
    /// <inheritdoc />
    public partial class MCSS_API_1_MIG_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "activity_Control_Triggers",
                columns: table => new
                {
                    Activity_Control_Trigger_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "5, 1"),
                    Activity_Control_Trigger_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Activity_Control_Trigger_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Activity_Control_Trigger_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activity_Control_Trigger_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activity_Control_Trigger_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activity_Control_Trigger_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_activity_Control_Triggers", x => x.Activity_Control_Trigger_Id);
                });

            migrationBuilder.CreateTable(
                name: "class_Details",
                columns: table => new
                {
                    Class_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "10, 1"),
                    Class_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Class_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Class_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Class_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Class_Last_Update_time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_class_Details", x => x.Class_Id);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    Department_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "30, 1"),
                    Department_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Department_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department_Creation_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Department_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departments", x => x.Department_Id);
                });

            migrationBuilder.CreateTable(
                name: "extraCurriculars",
                columns: table => new
                {
                    ECC_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "55, 1"),
                    ECC_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ECC_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ECC_Creation_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_extraCurriculars", x => x.ECC_Id);
                });

            migrationBuilder.CreateTable(
                name: "manager_Details",
                columns: table => new
                {
                    Manager_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "70, 1"),
                    Manager_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Manager_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Manager_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Age = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Manager_Other_Occupation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Motivation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Note_To_The_World = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Home_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Manager_Work_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Manager_Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Register_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Manager_Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Tribe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Nin = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    Manager_Last_Update_Occur_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Manager_State_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Country_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Residential_State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_Creation_Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_manager_Details", x => x.Manager_Id);
                });

            migrationBuilder.CreateTable(
                name: "owner_Assistant_Details",
                columns: table => new
                {
                    Owner_Assistant_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "75, 1"),
                    Owner_Assistant_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Owner_Assistant_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Owner_Assistant_Email_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_Nin = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    Owner_Assistant_Tribe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Owner_Assistant_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_Age = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Owner_Assistant_Other_Occupation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_House_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_Home_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Owner_Assistant_Work_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Owner_Assistant_Registration_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Owner_Assistant_Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_State_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_Country_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_Residential_State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Assistant_Creation_Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_owner_Assistant_Details", x => x.Owner_Assistant_Id);
                });

            migrationBuilder.CreateTable(
                name: "owner_Details",
                columns: table => new
                {
                    Owner_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "80, 1"),
                    Owner_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Owner_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Owner_Email_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Nin = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    Owner_Tribe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Owner_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Age = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Owner_Other_Occupation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Motivation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Note_To_The_World = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Home_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Owner_Work_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Owner_Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Registration_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Owner_Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_State_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Country_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner_Residential_State = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_owner_Details", x => x.Owner_Id);
                });

            migrationBuilder.CreateTable(
                name: "school_Open_Date",
                columns: table => new
                {
                    School_Open_Date_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "110, 1"),
                    School_Open_Date_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Open_Date_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Open_Date_One = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Open_Date_Two = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Open_Date_Three = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Open_Date_Four = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Open_Date_Five = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Open_Date_Six = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Open_Date_Seven = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Open_Date_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Open_Date_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_school_Open_Date", x => x.School_Open_Date_Id);
                });

            migrationBuilder.CreateTable(
                name: "sessions",
                columns: table => new
                {
                    Session_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "125, 1"),
                    Session_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Session_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Session_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Session_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Session_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sessions", x => x.Session_Id);
                });

            migrationBuilder.CreateTable(
                name: "staff_Categories",
                columns: table => new
                {
                    Staff_Category_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "130, 1"),
                    Staff_Category_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Category_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Category_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Category_Pay = table.Column<decimal>(type: "decimal(20,2)", nullable: false),
                    All_Staff_Category_Raise = table.Column<decimal>(type: "decimal(20,2)", nullable: false),
                    All_Staff_Category_Cut = table.Column<decimal>(type: "decimal(20,2)", nullable: false),
                    Staff_Category_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Staff_Category_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_Categories", x => x.Staff_Category_Id);
                });

            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    Status_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "145, 1"),
                    Status_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statuses", x => x.Status_Id);
                });

            migrationBuilder.CreateTable(
                name: "subjects",
                columns: table => new
                {
                    Subject_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "190, 1"),
                    Subject_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Subject_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Subject_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject_Creation_time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Subject_Last_Update_time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subjects", x => x.Subject_Id);
                });

            migrationBuilder.CreateTable(
                name: "terms",
                columns: table => new
                {
                    Term_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "205, 1"),
                    Term_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Term_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Term_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Term_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_terms", x => x.Term_Id);
                });

            migrationBuilder.CreateTable(
                name: "activity_Control_Logs",
                columns: table => new
                {
                    Activity_Control_Log_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "0, 1"),
                    Activity_Control_Log_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Activity_Control_Log_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Activity_Control_Trigger_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Activity_Control_Trigger_Id = table.Column<long>(type: "bigint", nullable: false),
                    Activity_Control_Log_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activity_Control_Log_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_activity_Control_Logs", x => x.Activity_Control_Log_Id);
                    table.ForeignKey(
                        name: "FK_activity_Control_Logs_activity_Control_Triggers_Activity_Control_Trigger_Id",
                        column: x => x.Activity_Control_Trigger_Id,
                        principalTable: "activity_Control_Triggers",
                        principalColumn: "Activity_Control_Trigger_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "schools",
                columns: table => new
                {
                    School_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "90, 1"),
                    School_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Phone_Number_One = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    School_Phone_Number_Two = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    School_Email_Address_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Email_Address_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Type_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Type_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Count = table.Column<int>(type: "int", nullable: false),
                    School_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Owner_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Owner_Id = table.Column<long>(type: "bigint", nullable: false),
                    School_Manager_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Manager_Id = table.Column<long>(type: "bigint", nullable: false),
                    School_Owner_Assistant_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Owner_Assistant_Id = table.Column<long>(type: "bigint", nullable: false),
                    School_Motto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Vision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Description_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Description_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Description_Three = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Open_Date_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Open_Date_Id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_schools", x => x.School_Id);
                    table.ForeignKey(
                        name: "FK_schools_manager_Details_School_Manager_Id",
                        column: x => x.School_Manager_Id,
                        principalTable: "manager_Details",
                        principalColumn: "Manager_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_schools_owner_Assistant_Details_School_Owner_Id",
                        column: x => x.School_Owner_Id,
                        principalTable: "owner_Assistant_Details",
                        principalColumn: "Owner_Assistant_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_schools_owner_Details_School_Owner_Id",
                        column: x => x.School_Owner_Id,
                        principalTable: "owner_Details",
                        principalColumn: "Owner_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_schools_school_Open_Date_School_Open_Date_Id",
                        column: x => x.School_Open_Date_Id,
                        principalTable: "school_Open_Date",
                        principalColumn: "School_Open_Date_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "class_Session_And_Terms",
                columns: table => new
                {
                    CST_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "15, 1"),
                    CST_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Class_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Class_Id = table.Column<long>(type: "bigint", nullable: false),
                    Term_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Term_Id = table.Column<long>(type: "bigint", nullable: false),
                    Session_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Session_Id = table.Column<long>(type: "bigint", nullable: false),
                    CST_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CST_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_class_Session_And_Terms", x => x.CST_Id);
                    table.UniqueConstraint("AK_class_Session_And_Terms_Class_Id_Session_Id_Term_Id", x => new { x.Class_Id, x.Session_Id, x.Term_Id });
                    table.ForeignKey(
                        name: "FK_class_Session_And_Terms_class_Details_Class_Id",
                        column: x => x.Class_Id,
                        principalTable: "class_Details",
                        principalColumn: "Class_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Session_And_Terms_sessions_Session_Id",
                        column: x => x.Session_Id,
                        principalTable: "sessions",
                        principalColumn: "Session_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Session_And_Terms_terms_Term_Id",
                        column: x => x.Term_Id,
                        principalTable: "terms",
                        principalColumn: "Term_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "schools_branch",
                columns: table => new
                {
                    School_Branch_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "95, 1"),
                    School_Branch_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Branch_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Branch_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Email_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Email_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Open_Date_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Branch_Open_Date_Id = table.Column<long>(type: "bigint", nullable: false),
                    School_Branch_Creation_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Branch_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_schools_branch", x => x.School_Branch_Id);
                    table.ForeignKey(
                        name: "FK_schools_branch_school_Open_Date_School_Branch_Open_Date_Id",
                        column: x => x.School_Branch_Open_Date_Id,
                        principalTable: "school_Open_Date",
                        principalColumn: "School_Open_Date_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_schools_branch_schools_School_Id",
                        column: x => x.School_Id,
                        principalTable: "schools",
                        principalColumn: "School_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "continuous_Assessment",
                columns: table => new
                {
                    CA_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "25, 1"),
                    CA_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CA_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CA_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    CA_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CA_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_continuous_Assessment", x => x.CA_Id);
                    table.ForeignKey(
                        name: "FK_continuous_Assessment_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "exams",
                columns: table => new
                {
                    Exam_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "45, 1"),
                    Exam_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Exam_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Exam_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    Exam_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Exam_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exams", x => x.Exam_Id);
                    table.ForeignKey(
                        name: "FK_exams_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "parents",
                columns: table => new
                {
                    Parent_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "85, 1"),
                    Parent_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_State_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Country_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Home_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Parent_Work_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Parent_Occupation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Email_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Register_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Parent_Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_School_Branch_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_School_Branch_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_Nin = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    Parent_First_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Middle_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Last_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Tribe_Or_Clan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Residential_State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parent_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Parent_Gender = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parents", x => x.Parent_Id);
                    table.ForeignKey(
                        name: "FK_parents_schools_branch_Parent_School_Branch_Id",
                        column: x => x.Parent_School_Branch_Id,
                        principalTable: "schools_branch",
                        principalColumn: "School_Branch_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staffs",
                columns: table => new
                {
                    Staff_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "210, 1"),
                    Staff_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Category_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Category_Id = table.Column<long>(type: "bigint", nullable: false),
                    Staff_First_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Middle_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Last_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Age = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Staff_Nin = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    Staff_Previous_Job = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Reason_For_Leaving_Previous_Job = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Home_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Staff_Work_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Staff_Email_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Pay_Raise = table.Column<decimal>(type: "decimal(20,2)", nullable: false),
                    Staff_Pay_Cut = table.Column<decimal>(type: "decimal(20,2)", nullable: false),
                    Staff_Pay = table.Column<decimal>(type: "decimal(20,2)", nullable: false),
                    Staff_Category_Pay_Option = table.Column<bool>(type: "bit", nullable: false),
                    School_Branch_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Branch_Id = table.Column<long>(type: "bigint", nullable: false),
                    IsStaffTeacher = table.Column<bool>(type: "bit", nullable: false),
                    Staff_Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Residential_State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Country_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_State_Of_Origin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Staff_Registeration_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Staff_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staffs", x => x.Staff_Id);
                    table.ForeignKey(
                        name: "FK_staffs_schools_branch_School_Branch_Id",
                        column: x => x.School_Branch_Id,
                        principalTable: "schools_branch",
                        principalColumn: "School_Branch_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_staffs_staff_Categories_Staff_Category_Id",
                        column: x => x.Staff_Category_Id,
                        principalTable: "staff_Categories",
                        principalColumn: "Staff_Category_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "students",
                columns: table => new
                {
                    Student_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "150, 1"),
                    Student_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_First_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Middle_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Last_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Current_Class_To_Join = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Branch_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Home_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Email_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Date_Of_Birth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Student_Register_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Student_Phone_Number = table.Column<decimal>(type: "decimal(14,0)", nullable: false),
                    Student_State_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Country_Of_Birth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_students", x => x.Student_Id);
                    table.ForeignKey(
                        name: "FK_students_schools_branch_School_Branch_Id",
                        column: x => x.School_Branch_Id,
                        principalTable: "schools_branch",
                        principalColumn: "School_Branch_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_Id_To_Ecc_Co_Leader_Id_Generations",
                columns: table => new
                {
                    ECC_Co_Leader_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "135, 1"),
                    ECC_Co_Leader_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Co_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Co_Leader_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Co_Leader_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_Id_To_Ecc_Co_Leader_Id_Generations", x => x.ECC_Co_Leader_Id);
                    table.ForeignKey(
                        name: "FK_staff_Id_To_Ecc_Co_Leader_Id_Generations_staffs_Staff_Id",
                        column: x => x.Staff_Id,
                        principalTable: "staffs",
                        principalColumn: "Staff_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_Id_To_Ecc_Leader_Id_Generations",
                columns: table => new
                {
                    ECC_Leader_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "135, 1"),
                    ECC_Leader_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Staff_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Leader_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Leader_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_Id_To_Ecc_Leader_Id_Generations", x => x.ECC_Leader_Id);
                    table.ForeignKey(
                        name: "FK_staff_Id_To_Ecc_Leader_Id_Generations_staffs_Staff_Id",
                        column: x => x.Staff_Id,
                        principalTable: "staffs",
                        principalColumn: "Staff_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_To_Teacher_Id_Generators",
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
                    table.PrimaryKey("PK_staff_To_Teacher_Id_Generators", x => x.Teacher_Id);
                    table.ForeignKey(
                        name: "FK_staff_To_Teacher_Id_Generators_staffs_Staff_Id",
                        column: x => x.Staff_Id,
                        principalTable: "staffs",
                        principalColumn: "Staff_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_Id_To_Ecc_Co_Leader_Id_Generations",
                columns: table => new
                {
                    ECC_Co_Leader_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "155, 1"),
                    ECC_Co_Leader_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Co_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Co_Leader_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Co_Leader_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_Id_To_Ecc_Co_Leader_Id_Generations", x => x.ECC_Co_Leader_Id);
                    table.ForeignKey(
                        name: "FK_student_Id_To_Ecc_Co_Leader_Id_Generations_students_Student_Id",
                        column: x => x.Student_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_Id_To_Ecc_Leader_Id_Generations",
                columns: table => new
                {
                    ECC_Leader_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "160, 1"),
                    ECC_Leader_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Leader_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Leader_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_Id_To_Ecc_Leader_Id_Generations", x => x.ECC_Leader_Id);
                    table.ForeignKey(
                        name: "FK_student_Id_To_Ecc_Leader_Id_Generations_students_Student_Id",
                        column: x => x.Student_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations",
                columns: table => new
                {
                    ECC_Team_Captain_Assistant_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "165, 1"),
                    ECC_Team_Captain_Assistant_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Team_Captain_Assistant_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Team_Captain_Assistant_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Team_Captain_Assistant_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations", x => x.ECC_Team_Captain_Assistant_Id);
                    table.ForeignKey(
                        name: "FK_student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations_students_Student_Id",
                        column: x => x.Student_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_Id_To_Ecc_Team_Captain_Id_Generations",
                columns: table => new
                {
                    ECC_Team_Captain_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "170, 1"),
                    ECC_Team_Captain_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Team_Captain_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Team_Captain_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Team_Captain_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_Id_To_Ecc_Team_Captain_Id_Generations", x => x.ECC_Team_Captain_Id);
                    table.ForeignKey(
                        name: "FK_student_Id_To_Ecc_Team_Captain_Id_Generations_students_Student_Id",
                        column: x => x.Student_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_To_Parent_Registrations",
                columns: table => new
                {
                    STPR_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "185, 1"),
                    STPR_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Id = table.Column<long>(type: "bigint", nullable: false),
                    Parent_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Parent_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    STPR_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_To_Parent_Registrations", x => x.STPR_Id);
                    table.UniqueConstraint("AK_student_To_Parent_Registrations_Student_Id_Parent_Id", x => new { x.Student_Id, x.Parent_Id });
                    table.ForeignKey(
                        name: "FK_student_To_Parent_Registrations_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_To_Parent_Registrations_parents_Parent_Id",
                        column: x => x.Parent_Id,
                        principalTable: "parents",
                        principalColumn: "Parent_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_To_Parent_Registrations_statuses_Parent_Approval_Status_Id",
                        column: x => x.Parent_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_To_Parent_Registrations_statuses_Student_Approval_Status_Id",
                        column: x => x.Student_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_To_Parent_Registrations_students_Student_Id",
                        column: x => x.Student_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "department_Subject_Teachers",
                columns: table => new
                {
                    Dept_Subj_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "35, 1"),
                    Dept_Subj_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Dept_Subj_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Department_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Department_Id = table.Column<long>(type: "bigint", nullable: false),
                    Subject_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Subject_Id = table.Column<long>(type: "bigint", nullable: false),
                    Teacher_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Teacher_Id = table.Column<long>(type: "bigint", nullable: false),
                    Dept_Subj_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Dept_Subj_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_department_Subject_Teachers", x => x.Dept_Subj_Id);
                    table.UniqueConstraint("AK_department_Subject_Teachers_Subject_Id_Teacher_Id_Department_Id", x => new { x.Subject_Id, x.Teacher_Id, x.Department_Id });
                    table.ForeignKey(
                        name: "FK_department_Subject_Teachers_departments_Department_Id",
                        column: x => x.Department_Id,
                        principalTable: "departments",
                        principalColumn: "Department_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_department_Subject_Teachers_staff_To_Teacher_Id_Generators_Teacher_Id",
                        column: x => x.Teacher_Id,
                        principalTable: "staff_To_Teacher_Id_Generators",
                        principalColumn: "Teacher_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_department_Subject_Teachers_subjects_Subject_Id",
                        column: x => x.Subject_Id,
                        principalTable: "subjects",
                        principalColumn: "Subject_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "extraCurricular_Leadership_Assignments",
                columns: table => new
                {
                    ECLA_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "65, 1"),
                    ECLA_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECLA_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Is_Leader_A_Staff = table.Column<bool>(type: "bit", nullable: false),
                    Is_Co_Leader_A_Staff = table.Column<bool>(type: "bit", nullable: false),
                    Set_Representatives_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Set_Representatives_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Admin_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Admin_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Leader_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Co_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Co_Leader_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Student_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Student_Leader_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Co_Student_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Co_Student_Leader_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Student_Team_Captain_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Student_Team_Captain_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Student_Team_Captain_Assistant_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Student_Team_Captain_Assistant_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Leader_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ECC_Co_Leader_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ECC_Student_Team_Captain_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ECC_Student_Team_Captain_Assistant_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ECLA_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECLA_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_extraCurricular_Leadership_Assignments", x => x.ECLA_Id);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leadership_Assignments_extraCurriculars_ECC_Id",
                        column: x => x.ECC_Id,
                        principalTable: "extraCurriculars",
                        principalColumn: "ECC_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leadership_Assignments_staff_Id_To_Ecc_Leader_Id_Generations_ECC_Leader_Id",
                        column: x => x.ECC_Leader_Id,
                        principalTable: "staff_Id_To_Ecc_Leader_Id_Generations",
                        principalColumn: "ECC_Leader_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leadership_Assignments_statuses_Admin_Approval_Status_Id",
                        column: x => x.Admin_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leadership_Assignments_statuses_Set_Representatives_Approval_Status_Id",
                        column: x => x.Set_Representatives_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leadership_Assignments_student_Id_To_Ecc_Co_Leader_Id_Generations_ECC_Co_Leader_Id",
                        column: x => x.ECC_Co_Leader_Id,
                        principalTable: "student_Id_To_Ecc_Co_Leader_Id_Generations",
                        principalColumn: "ECC_Co_Leader_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leadership_Assignments_student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations_ECC_Leader_Id",
                        column: x => x.ECC_Leader_Id,
                        principalTable: "student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations",
                        principalColumn: "ECC_Team_Captain_Assistant_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leadership_Assignments_student_Id_To_Ecc_Team_Captain_Id_Generations_ECC_Student_Team_Captain_Assistant_Id",
                        column: x => x.ECC_Student_Team_Captain_Assistant_Id,
                        principalTable: "student_Id_To_Ecc_Team_Captain_Id_Generations",
                        principalColumn: "ECC_Team_Captain_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "teacher_To_Stud_Class_And_Dept_Regs",
                columns: table => new
                {
                    TTSCDG_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "200, 1"),
                    TTSCDG_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Dept_Subj_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Dept_Subj_Id = table.Column<long>(type: "bigint", nullable: false),
                    Teacher_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Teacher_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Teacher_To_Student_Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stud_Reason_For_Joining_Class_To_Teacher = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TTSCDG_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TTSCDG_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Is_Subject_Withdrawn = table.Column<bool>(type: "bit", nullable: false),
                    Is_Subject_Replaced = table.Column<bool>(type: "bit", nullable: false),
                    Has_Subj_Undergone_Replacement_For_Different_Subj = table.Column<bool>(type: "bit", nullable: false),
                    Teacher_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Teacher_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teacher_To_Stud_Class_And_Dept_Regs", x => x.TTSCDG_Id);
                    table.UniqueConstraint("AK_teacher_To_Stud_Class_And_Dept_Regs_Dept_Subj_Id_Student_Id_Teacher_Id", x => new { x.Dept_Subj_Id, x.Student_Id, x.Teacher_Id });
                    table.ForeignKey(
                        name: "FK_teacher_To_Stud_Class_And_Dept_Regs_department_Subject_Teachers_Dept_Subj_Id",
                        column: x => x.Dept_Subj_Id,
                        principalTable: "department_Subject_Teachers",
                        principalColumn: "Dept_Subj_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teacher_To_Stud_Class_And_Dept_Regs_staff_To_Teacher_Id_Generators_Teacher_Id",
                        column: x => x.Teacher_Id,
                        principalTable: "staff_To_Teacher_Id_Generators",
                        principalColumn: "Teacher_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teacher_To_Stud_Class_And_Dept_Regs_statuses_Student_Approval_Status_Id",
                        column: x => x.Student_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teacher_To_Stud_Class_And_Dept_Regs_statuses_Teacher_Approval_Status_Id",
                        column: x => x.Teacher_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teacher_To_Stud_Class_And_Dept_Regs_students_Student_Id",
                        column: x => x.Student_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                columns: table => new
                {
                    ECCLTS_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "40, 1"),
                    ECCLTS_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECCLTS_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Leader_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Leader_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Leader_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECC_Leader_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_To_ECC_Leader_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_To_ECC_Leader_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Leader_To_Student_Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Reason_For_Joining_ECC_Note_To_Teacher = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ECCLTS_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECCLTS_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations", x => x.ECCLTS_Id);
                    table.UniqueConstraint("AK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_ECC_Leader_Id_Student_Id", x => new { x.ECC_Leader_Id, x.Student_Id });
                    table.ForeignKey(
                        name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_extraCurricular_Leadership_Assignments_ECC_Leader_Id",
                        column: x => x.ECC_Leader_Id,
                        principalTable: "extraCurricular_Leadership_Assignments",
                        principalColumn: "ECLA_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_staff_Id_To_Ecc_Leader_Id_Generations_ECC_Leader_Id",
                        column: x => x.ECC_Leader_Id,
                        principalTable: "staff_Id_To_Ecc_Leader_Id_Generations",
                        principalColumn: "ECC_Leader_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_statuses_ECC_Leader_Approval_Status_Id",
                        column: x => x.ECC_Leader_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_statuses_Student_To_ECC_Leader_Approval_Status_Id",
                        column: x => x.Student_To_ECC_Leader_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_student_Id_To_Ecc_Leader_Id_Generations_ECC_Leader_Id",
                        column: x => x.ECC_Leader_Id,
                        principalTable: "student_Id_To_Ecc_Leader_Id_Generations",
                        principalColumn: "ECC_Leader_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_students_Student_Id",
                        column: x => x.Student_Id,
                        principalTable: "students",
                        principalColumn: "Student_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "exams_report",
                columns: table => new
                {
                    Exam_Report_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "50, 1"),
                    Exam_Report_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Exam_Report_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Exam_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Exam_Id = table.Column<long>(type: "bigint", nullable: false),
                    TTSCDG_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Exam_Score_60 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Exam_Report_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Exam_Report_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exams_report", x => x.Exam_Report_Id);
                    table.ForeignKey(
                        name: "FK_exams_report_exams_Exam_Id",
                        column: x => x.Exam_Id,
                        principalTable: "exams",
                        principalColumn: "Exam_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_exams_report_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id",
                        column: x => x.TTSCDG_Id,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_Subject_Replacement_Requests",
                columns: table => new
                {
                    Subj_Replacement_Request_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "175, 1"),
                    Subj_Replacement_Request_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Subj_Replacement_Request_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Admin_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Admin_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Stud_Subj_Replacement_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subj_Replacement_Request_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Subj_Replacement_Request_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TTSCDG_Hi_De_To_Remove = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id_To_Remove = table.Column<long>(type: "bigint", nullable: false),
                    TTSCDG_Hi_De_To_Add = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id_To_Add = table.Column<long>(type: "bigint", nullable: false),
                    Subject_Replacement_Request_Count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_Subject_Replacement_Requests", x => x.Subj_Replacement_Request_Id);
                    table.ForeignKey(
                        name: "FK_student_Subject_Replacement_Requests_statuses_Admin_Approval_Status_Id",
                        column: x => x.Admin_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_Subject_Replacement_Requests_statuses_Student_Approval_Status_Id",
                        column: x => x.Student_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_Subject_Replacement_Requests_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id_To_Add",
                        column: x => x.TTSCDG_Id_To_Add,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_Subject_Replacement_Requests_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id_To_Remove",
                        column: x => x.TTSCDG_Id_To_Remove,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_Subject_Withdrawal_Requests",
                columns: table => new
                {
                    Withdrawal_Request_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "180, 1"),
                    Withdrawal_Request_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Withdrawal_Request_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Admin_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Admin_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Student_Approval_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Approval_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    Stud_Subj_Drop_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Withdrawal_Request_Creation_Datetime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Withdrawal_Request_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TTSCDG_Hi_De_To_Drop = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id_To_Drop = table.Column<long>(type: "bigint", nullable: false),
                    Subject_Withdrawal_Request_Count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_Subject_Withdrawal_Requests", x => x.Withdrawal_Request_Id);
                    table.ForeignKey(
                        name: "FK_student_Subject_Withdrawal_Requests_statuses_Admin_Approval_Status_Id",
                        column: x => x.Admin_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_Subject_Withdrawal_Requests_statuses_Student_Approval_Status_Id",
                        column: x => x.Student_Approval_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_Subject_Withdrawal_Requests_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id_To_Drop",
                        column: x => x.TTSCDG_Id_To_Drop,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "teacher_Continuous_Assessment_Reports",
                columns: table => new
                {
                    TCAR_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "195, 1"),
                    TCAR_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TCAR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CA_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CA_Id = table.Column<long>(type: "bigint", nullable: false),
                    TTSCDG_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id = table.Column<long>(type: "bigint", nullable: false),
                    ClassWork_Score_40 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Assignment_Score_40 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Test_Score_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    CA_Score_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    TCAR_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TCAR_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teacher_Continuous_Assessment_Reports", x => x.TCAR_Id);
                    table.ForeignKey(
                        name: "FK_teacher_Continuous_Assessment_Reports_continuous_Assessment_CA_Id",
                        column: x => x.CA_Id,
                        principalTable: "continuous_Assessment",
                        principalColumn: "CA_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teacher_Continuous_Assessment_Reports_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id",
                        column: x => x.TTSCDG_Id,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "extraCurricular_Leader_To_Student_Reports",
                columns: table => new
                {
                    ECLR_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "60, 1"),
                    ECLR_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECLR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student_Performance_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Student_Resolve_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Student_Participation_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Student_Attendance_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Student_ExtraCurricular_Average_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Total_Awards = table.Column<decimal>(type: "decimal(5,0)", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    Leaders_Comment_On_Student = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ECLA_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECLA_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECCLTS_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECCLTS_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECLR_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECLR_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_extraCurricular_Leader_To_Student_Reports", x => x.ECLR_Id);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leader_To_Student_Reports_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leader_To_Student_Reports_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_ECCLTS_Id",
                        column: x => x.ECCLTS_Id,
                        principalTable: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                        principalColumn: "ECCLTS_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_extraCurricular_Leader_To_Student_Reports_extraCurricular_Leadership_Assignments_ECLR_Id",
                        column: x => x.ECLR_Id,
                        principalTable: "extraCurricular_Leadership_Assignments",
                        principalColumn: "ECLA_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "school_Exam_Reports",
                columns: table => new
                {
                    School_Exam_Report_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "105, 1"),
                    School_Exam_Report_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Exam_Report_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    Exam_Report_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Exam_Report_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Four_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Four_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Five_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Five_Id = table.Column<long>(type: "bigint", nullable: false),
                    Teacher_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Class_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam_Student_Score_60 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Session_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TTSCDG_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id = table.Column<long>(type: "bigint", nullable: false),
                    School_Exam_Report_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Exam_Report_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    School_Exam_Report_Partial_Activity_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    School_Exam_Report_Partial_Activity_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    School_Exam_Report_Partial_Activity_Status_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_school_Exam_Reports", x => x.School_Exam_Report_Id);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_exams_report_Exam_Report_Id",
                        column: x => x.Exam_Report_Id,
                        principalTable: "exams_report",
                        principalColumn: "Exam_Report_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_statuses_School_Exam_Report_Partial_Activity_Status_Id",
                        column: x => x.School_Exam_Report_Partial_Activity_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                        column: x => x.STPR_Five_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                        column: x => x.STPR_Four_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_One_Id",
                        column: x => x.STPR_One_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                        column: x => x.STPR_Three_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                        column: x => x.STPR_Two_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Exam_Reports_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id",
                        column: x => x.TTSCDG_Id,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "school_Continuous_Assessment_Reports",
                columns: table => new
                {
                    SCAR_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "100, 1"),
                    SCAR_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SCAR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TCAR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TCAR_Id = table.Column<long>(type: "bigint", nullable: false),
                    TTSCDG_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id = table.Column<long>(type: "bigint", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    Teacher_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Continuous_Assessment_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Class_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Session_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Class_Work_Score_40 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Assignment_Score_40 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Test_Score_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    CA_Score_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    STPR_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Four_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Four_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Five_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Five_Id = table.Column<long>(type: "bigint", nullable: false),
                    SCAR_Partial_Activity_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SCAR_Partial_Activity_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    SCAR_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SCAR_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SCAR_Partial_Activity_Status_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_school_Continuous_Assessment_Reports", x => x.SCAR_Id);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_statuses_SCAR_Partial_Activity_Status_Id",
                        column: x => x.SCAR_Partial_Activity_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                        column: x => x.STPR_Five_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                        column: x => x.STPR_Four_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_One_Id",
                        column: x => x.STPR_One_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                        column: x => x.STPR_Three_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                        column: x => x.STPR_Two_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_teacher_Continuous_Assessment_Reports_TCAR_Id",
                        column: x => x.TCAR_Id,
                        principalTable: "teacher_Continuous_Assessment_Reports",
                        principalColumn: "TCAR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Continuous_Assessment_Reports_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id",
                        column: x => x.TTSCDG_Id,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "class_Term_Subject_Reports",
                columns: table => new
                {
                    CTSR_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "20, 1"),
                    CTSR_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CTSR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    TTSCDG_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id = table.Column<long>(type: "bigint", nullable: false),
                    TCAR_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TCAR_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    TCAR_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TCAR_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    Exam_Report_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Exam_Report_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECCLTS_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECCLTS_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECLR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECLR_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECLA_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ECLA_Id = table.Column<long>(type: "bigint", nullable: false),
                    Term_Subject_Total_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    CTSR_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CTSR_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_class_Term_Subject_Reports", x => x.CTSR_Id);
                    table.ForeignKey(
                        name: "FK_class_Term_Subject_Reports_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Term_Subject_Reports_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_ECCLTS_Id",
                        column: x => x.ECCLTS_Id,
                        principalTable: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                        principalColumn: "ECCLTS_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Term_Subject_Reports_exams_report_Exam_Report_Id",
                        column: x => x.Exam_Report_Id,
                        principalTable: "exams_report",
                        principalColumn: "Exam_Report_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Term_Subject_Reports_extraCurricular_Leader_To_Student_Reports_ECLR_Id",
                        column: x => x.ECLR_Id,
                        principalTable: "extraCurricular_Leader_To_Student_Reports",
                        principalColumn: "ECLR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Term_Subject_Reports_extraCurricular_Leadership_Assignments_ECLA_Id",
                        column: x => x.ECLA_Id,
                        principalTable: "extraCurricular_Leadership_Assignments",
                        principalColumn: "ECLA_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Term_Subject_Reports_teacher_Continuous_Assessment_Reports_TCAR_One_Id",
                        column: x => x.TCAR_One_Id,
                        principalTable: "teacher_Continuous_Assessment_Reports",
                        principalColumn: "TCAR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Term_Subject_Reports_teacher_Continuous_Assessment_Reports_TCAR_Two_Id",
                        column: x => x.TCAR_Two_Id,
                        principalTable: "teacher_Continuous_Assessment_Reports",
                        principalColumn: "TCAR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_Term_Subject_Reports_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id",
                        column: x => x.TTSCDG_Id,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                columns: table => new
                {
                    SOCSTSR_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "115, 1"),
                    SOCSTSR_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SOCSTSR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Four_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Four_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Five_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Five_Id = table.Column<long>(type: "bigint", nullable: false),
                    Subject_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Class_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam_Name_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam_Name_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam_Name_Three = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam_Student_Score_One_60 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Exam_Student_Score_Two_60 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Exam_Student_Score_Three_60 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Session_Name_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Session_Name_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Session_Name_Three = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term_Name_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term_Name_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term_Name_Three = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CTSR_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CTSR_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    CTSR_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CTSR_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    CTSR_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CTSR_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    TN1_CA_Score_One_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    TN1_CA_Name_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN1_CA_Score_Two_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    TN1_CA_Name_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN2_CA_Score_One_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    TN2_CA_Name_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN2_CA_Score_Two_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    TN2_CA_Name_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN3_CA_Score_One_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    TN3_CA_Name_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN3_CA_Score_Two_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    T31_CA_Name_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN1_Subject_Total_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    TN2_Subject_Total_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    TN3_Subject_Total_score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    TTSCDG_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id = table.Column<long>(type: "bigint", nullable: false),
                    TN1_Student_ExtraCurricular_Activity_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    TN2_Student_ExtraCurricular_Activity_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    TN3_Student_ExtraCurricular_Activity_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    TN1_ECC_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN2_ECC_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN3_ECC_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN1_Total_Awards = table.Column<decimal>(type: "decimal(5,0)", nullable: false),
                    TN2_Total_Awards = table.Column<decimal>(type: "decimal(5,0)", nullable: false),
                    TN3_Total_Awards = table.Column<decimal>(type: "decimal(5,0)", nullable: false),
                    TN1_ECC_Activity_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN2_ECC_Activity_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TN3_ECC_Activity_Role_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SOCSTSR_Partial_Activity_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SOCSTSR_Partial_Activity_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    SOCSTSR_Partial_Activity_Status_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SOCSTSR_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SOCSTSR_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_school_Overall_Class_Session_AndTerm_Subject_Reports", x => x.SOCSTSR_Id);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_class_Term_Subject_Reports_CTSR_One_Id",
                        column: x => x.CTSR_One_Id,
                        principalTable: "class_Term_Subject_Reports",
                        principalColumn: "CTSR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_class_Term_Subject_Reports_CTSR_Three_Id",
                        column: x => x.CTSR_Three_Id,
                        principalTable: "class_Term_Subject_Reports",
                        principalColumn: "CTSR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_class_Term_Subject_Reports_CTSR_Two_Id",
                        column: x => x.CTSR_Two_Id,
                        principalTable: "class_Term_Subject_Reports",
                        principalColumn: "CTSR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_statuses_SOCSTSR_Partial_Activity_Status_Id",
                        column: x => x.SOCSTSR_Partial_Activity_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                        column: x => x.STPR_Five_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                        column: x => x.STPR_Four_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_One_Id",
                        column: x => x.STPR_One_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                        column: x => x.STPR_Three_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                        column: x => x.STPR_Two_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Session_AndTerm_Subject_Reports_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id",
                        column: x => x.TTSCDG_Id,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "school_Overall_Class_Term_Subject_Reports",
                columns: table => new
                {
                    SOCTSR_Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "120, 1"),
                    SOCTSR_Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SOCTSR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CTSR_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CTSR_Id = table.Column<long>(type: "bigint", nullable: false),
                    CST_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CST_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_One_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_One_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Two_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Two_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Three_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Three_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Four_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Four_Id = table.Column<long>(type: "bigint", nullable: false),
                    STPR_Five_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STPR_Five_Id = table.Column<long>(type: "bigint", nullable: false),
                    Subject_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Student_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Class_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam_Student_Score_60 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Session_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Classwork_Score_One_40 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Assignment_Score_One_40 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Test_Score_One_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    CA_Score_One_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    CA_Name_One = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Classwork_Score_Two_40 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Assignment_Score_Two_40 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    Test_Score_Two_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    CA_Score_Two_20 = table.Column<decimal>(type: "decimal(2,0)", nullable: false),
                    CA_Name_Two = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TTSCDG_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TTSCDG_Id = table.Column<long>(type: "bigint", nullable: false),
                    ECC_Student_Performance_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    ECC_Student_Resolve_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    ECC_Student_Participation_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    ECC_Student_Attendance_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    Term_Student_ExtraCurricular_Activity_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    ECC_Total_Awards = table.Column<decimal>(type: "decimal(5,0)", nullable: false),
                    Leaders_Comment_On_Student = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School_Branch_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term_Subject_Total_Score_100 = table.Column<decimal>(type: "decimal(3,0)", nullable: false),
                    ECC_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SOCTSR_Partial_Activity_Status_Hi_De = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SOCTSR_Partial_Activity_Status_Id = table.Column<long>(type: "bigint", nullable: false),
                    SOCTSR_Partial_Activity_Status_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SOCTSR_Creation_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SOCTSR_Last_Update_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ECC_Acitivity_Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_school_Overall_Class_Term_Subject_Reports", x => x.SOCTSR_Id);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_class_Session_And_Terms_CST_Id",
                        column: x => x.CST_Id,
                        principalTable: "class_Session_And_Terms",
                        principalColumn: "CST_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_class_Term_Subject_Reports_CTSR_Id",
                        column: x => x.CTSR_Id,
                        principalTable: "class_Term_Subject_Reports",
                        principalColumn: "CTSR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_statuses_SOCTSR_Partial_Activity_Status_Id",
                        column: x => x.SOCTSR_Partial_Activity_Status_Id,
                        principalTable: "statuses",
                        principalColumn: "Status_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Five_Id",
                        column: x => x.STPR_Five_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Four_Id",
                        column: x => x.STPR_Four_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_One_Id",
                        column: x => x.STPR_One_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Three_Id",
                        column: x => x.STPR_Three_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_student_To_Parent_Registrations_STPR_Two_Id",
                        column: x => x.STPR_Two_Id,
                        principalTable: "student_To_Parent_Registrations",
                        principalColumn: "STPR_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_school_Overall_Class_Term_Subject_Reports_teacher_To_Stud_Class_And_Dept_Regs_TTSCDG_Id",
                        column: x => x.TTSCDG_Id,
                        principalTable: "teacher_To_Stud_Class_And_Dept_Regs",
                        principalColumn: "TTSCDG_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_activity_Control_Logs_Activity_Control_Trigger_Id",
                table: "activity_Control_Logs",
                column: "Activity_Control_Trigger_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Session_And_Terms_Session_Id",
                table: "class_Session_And_Terms",
                column: "Session_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Session_And_Terms_Term_Id",
                table: "class_Session_And_Terms",
                column: "Term_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_CST_Id",
                table: "class_Term_Subject_Reports",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_ECCLTS_Id",
                table: "class_Term_Subject_Reports",
                column: "ECCLTS_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_ECLA_Id",
                table: "class_Term_Subject_Reports",
                column: "ECLA_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_ECLR_Id",
                table: "class_Term_Subject_Reports",
                column: "ECLR_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_Exam_Report_Id",
                table: "class_Term_Subject_Reports",
                column: "Exam_Report_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_TCAR_One_Id",
                table: "class_Term_Subject_Reports",
                column: "TCAR_One_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_TCAR_Two_Id",
                table: "class_Term_Subject_Reports",
                column: "TCAR_Two_Id");

            migrationBuilder.CreateIndex(
                name: "IX_class_Term_Subject_Reports_TTSCDG_Id",
                table: "class_Term_Subject_Reports",
                column: "TTSCDG_Id");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_Assessment_CST_Id",
                table: "continuous_Assessment",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_department_Subject_Teachers_Department_Id",
                table: "department_Subject_Teachers",
                column: "Department_Id");

            migrationBuilder.CreateIndex(
                name: "IX_department_Subject_Teachers_Teacher_Id",
                table: "department_Subject_Teachers",
                column: "Teacher_Id");

            migrationBuilder.CreateIndex(
                name: "IX_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_CST_Id",
                table: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_ECC_Leader_Approval_Status_Id",
                table: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                column: "ECC_Leader_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_Student_Id",
                table: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                column: "Student_Id");

            migrationBuilder.CreateIndex(
                name: "IX_eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations_Student_To_ECC_Leader_Approval_Status_Id",
                table: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations",
                column: "Student_To_ECC_Leader_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_exams_CST_Id",
                table: "exams",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_exams_report_Exam_Id",
                table: "exams_report",
                column: "Exam_Id");

            migrationBuilder.CreateIndex(
                name: "IX_exams_report_TTSCDG_Id",
                table: "exams_report",
                column: "TTSCDG_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leader_To_Student_Reports_CST_Id",
                table: "extraCurricular_Leader_To_Student_Reports",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leader_To_Student_Reports_ECCLTS_Id",
                table: "extraCurricular_Leader_To_Student_Reports",
                column: "ECCLTS_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leadership_Assignments_Admin_Approval_Status_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "Admin_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leadership_Assignments_ECC_Co_Leader_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "ECC_Co_Leader_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leadership_Assignments_ECC_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "ECC_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leadership_Assignments_ECC_Leader_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "ECC_Leader_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leadership_Assignments_ECC_Student_Team_Captain_Assistant_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "ECC_Student_Team_Captain_Assistant_Id");

            migrationBuilder.CreateIndex(
                name: "IX_extraCurricular_Leadership_Assignments_Set_Representatives_Approval_Status_Id",
                table: "extraCurricular_Leadership_Assignments",
                column: "Set_Representatives_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_parents_Parent_School_Branch_Id",
                table: "parents",
                column: "Parent_School_Branch_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Continuous_Assessment_Reports_CST_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "CST_Id");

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
                name: "IX_school_Continuous_Assessment_Reports_STPR_Two_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "STPR_Two_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Continuous_Assessment_Reports_TCAR_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "TCAR_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Continuous_Assessment_Reports_TTSCDG_Id",
                table: "school_Continuous_Assessment_Reports",
                column: "TTSCDG_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Exam_Reports_CST_Id",
                table: "school_Exam_Reports",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Exam_Reports_Exam_Report_Id",
                table: "school_Exam_Reports",
                column: "Exam_Report_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Exam_Reports_School_Exam_Report_Partial_Activity_Status_Id",
                table: "school_Exam_Reports",
                column: "School_Exam_Report_Partial_Activity_Status_Id");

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
                name: "IX_school_Exam_Reports_TTSCDG_Id",
                table: "school_Exam_Reports",
                column: "TTSCDG_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_CST_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_CTSR_One_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "CTSR_One_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_CTSR_Three_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "CTSR_Three_Id");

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
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_STPR_Two_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "STPR_Two_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Session_AndTerm_Subject_Reports_TTSCDG_Id",
                table: "school_Overall_Class_Session_AndTerm_Subject_Reports",
                column: "TTSCDG_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_CST_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_CTSR_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "CTSR_Id");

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
                name: "IX_school_Overall_Class_Term_Subject_Reports_STPR_Two_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "STPR_Two_Id");

            migrationBuilder.CreateIndex(
                name: "IX_school_Overall_Class_Term_Subject_Reports_TTSCDG_Id",
                table: "school_Overall_Class_Term_Subject_Reports",
                column: "TTSCDG_Id");

            migrationBuilder.CreateIndex(
                name: "IX_schools_School_Manager_Id",
                table: "schools",
                column: "School_Manager_Id");

            migrationBuilder.CreateIndex(
                name: "IX_schools_School_Open_Date_Id",
                table: "schools",
                column: "School_Open_Date_Id");

            migrationBuilder.CreateIndex(
                name: "IX_schools_School_Owner_Id",
                table: "schools",
                column: "School_Owner_Id");

            migrationBuilder.CreateIndex(
                name: "IX_schools_branch_School_Branch_Open_Date_Id",
                table: "schools_branch",
                column: "School_Branch_Open_Date_Id");

            migrationBuilder.CreateIndex(
                name: "IX_schools_branch_School_Id",
                table: "schools_branch",
                column: "School_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_Id_To_Ecc_Co_Leader_Id_Generations_Staff_Id",
                table: "staff_Id_To_Ecc_Co_Leader_Id_Generations",
                column: "Staff_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_Id_To_Ecc_Leader_Id_Generations_Staff_Id",
                table: "staff_Id_To_Ecc_Leader_Id_Generations",
                column: "Staff_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_To_Teacher_Id_Generators_Staff_Id",
                table: "staff_To_Teacher_Id_Generators",
                column: "Staff_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staffs_School_Branch_Id",
                table: "staffs",
                column: "School_Branch_Id");

            migrationBuilder.CreateIndex(
                name: "IX_staffs_Staff_Category_Id",
                table: "staffs",
                column: "Staff_Category_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Id_To_Ecc_Co_Leader_Id_Generations_Student_Id",
                table: "student_Id_To_Ecc_Co_Leader_Id_Generations",
                column: "Student_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Id_To_Ecc_Leader_Id_Generations_Student_Id",
                table: "student_Id_To_Ecc_Leader_Id_Generations",
                column: "Student_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations_Student_Id",
                table: "student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations",
                column: "Student_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Id_To_Ecc_Team_Captain_Id_Generations_Student_Id",
                table: "student_Id_To_Ecc_Team_Captain_Id_Generations",
                column: "Student_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Replacement_Requests_Admin_Approval_Status_Id",
                table: "student_Subject_Replacement_Requests",
                column: "Admin_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Replacement_Requests_Student_Approval_Status_Id",
                table: "student_Subject_Replacement_Requests",
                column: "Student_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Replacement_Requests_TTSCDG_Id_To_Add",
                table: "student_Subject_Replacement_Requests",
                column: "TTSCDG_Id_To_Add");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Replacement_Requests_TTSCDG_Id_To_Remove",
                table: "student_Subject_Replacement_Requests",
                column: "TTSCDG_Id_To_Remove");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Withdrawal_Requests_Admin_Approval_Status_Id",
                table: "student_Subject_Withdrawal_Requests",
                column: "Admin_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Withdrawal_Requests_Student_Approval_Status_Id",
                table: "student_Subject_Withdrawal_Requests",
                column: "Student_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_Subject_Withdrawal_Requests_TTSCDG_Id_To_Drop",
                table: "student_Subject_Withdrawal_Requests",
                column: "TTSCDG_Id_To_Drop");

            migrationBuilder.CreateIndex(
                name: "IX_student_To_Parent_Registrations_CST_Id",
                table: "student_To_Parent_Registrations",
                column: "CST_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_To_Parent_Registrations_Parent_Approval_Status_Id",
                table: "student_To_Parent_Registrations",
                column: "Parent_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_To_Parent_Registrations_Parent_Id",
                table: "student_To_Parent_Registrations",
                column: "Parent_Id");

            migrationBuilder.CreateIndex(
                name: "IX_student_To_Parent_Registrations_Student_Approval_Status_Id",
                table: "student_To_Parent_Registrations",
                column: "Student_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_students_School_Branch_Id",
                table: "students",
                column: "School_Branch_Id");

            migrationBuilder.CreateIndex(
                name: "IX_teacher_Continuous_Assessment_Reports_CA_Id",
                table: "teacher_Continuous_Assessment_Reports",
                column: "CA_Id");

            migrationBuilder.CreateIndex(
                name: "IX_teacher_Continuous_Assessment_Reports_TTSCDG_Id",
                table: "teacher_Continuous_Assessment_Reports",
                column: "TTSCDG_Id");

            migrationBuilder.CreateIndex(
                name: "IX_teacher_To_Stud_Class_And_Dept_Regs_Student_Approval_Status_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs",
                column: "Student_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_teacher_To_Stud_Class_And_Dept_Regs_Student_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs",
                column: "Student_Id");

            migrationBuilder.CreateIndex(
                name: "IX_teacher_To_Stud_Class_And_Dept_Regs_Teacher_Approval_Status_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs",
                column: "Teacher_Approval_Status_Id");

            migrationBuilder.CreateIndex(
                name: "IX_teacher_To_Stud_Class_And_Dept_Regs_Teacher_Id",
                table: "teacher_To_Stud_Class_And_Dept_Regs",
                column: "Teacher_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activity_Control_Logs");

            migrationBuilder.DropTable(
                name: "school_Continuous_Assessment_Reports");

            migrationBuilder.DropTable(
                name: "school_Exam_Reports");

            migrationBuilder.DropTable(
                name: "school_Overall_Class_Session_AndTerm_Subject_Reports");

            migrationBuilder.DropTable(
                name: "school_Overall_Class_Term_Subject_Reports");

            migrationBuilder.DropTable(
                name: "staff_Id_To_Ecc_Co_Leader_Id_Generations");

            migrationBuilder.DropTable(
                name: "student_Subject_Replacement_Requests");

            migrationBuilder.DropTable(
                name: "student_Subject_Withdrawal_Requests");

            migrationBuilder.DropTable(
                name: "activity_Control_Triggers");

            migrationBuilder.DropTable(
                name: "class_Term_Subject_Reports");

            migrationBuilder.DropTable(
                name: "student_To_Parent_Registrations");

            migrationBuilder.DropTable(
                name: "exams_report");

            migrationBuilder.DropTable(
                name: "extraCurricular_Leader_To_Student_Reports");

            migrationBuilder.DropTable(
                name: "teacher_Continuous_Assessment_Reports");

            migrationBuilder.DropTable(
                name: "parents");

            migrationBuilder.DropTable(
                name: "exams");

            migrationBuilder.DropTable(
                name: "eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations");

            migrationBuilder.DropTable(
                name: "continuous_Assessment");

            migrationBuilder.DropTable(
                name: "teacher_To_Stud_Class_And_Dept_Regs");

            migrationBuilder.DropTable(
                name: "extraCurricular_Leadership_Assignments");

            migrationBuilder.DropTable(
                name: "student_Id_To_Ecc_Leader_Id_Generations");

            migrationBuilder.DropTable(
                name: "class_Session_And_Terms");

            migrationBuilder.DropTable(
                name: "department_Subject_Teachers");

            migrationBuilder.DropTable(
                name: "extraCurriculars");

            migrationBuilder.DropTable(
                name: "staff_Id_To_Ecc_Leader_Id_Generations");

            migrationBuilder.DropTable(
                name: "statuses");

            migrationBuilder.DropTable(
                name: "student_Id_To_Ecc_Co_Leader_Id_Generations");

            migrationBuilder.DropTable(
                name: "student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations");

            migrationBuilder.DropTable(
                name: "student_Id_To_Ecc_Team_Captain_Id_Generations");

            migrationBuilder.DropTable(
                name: "class_Details");

            migrationBuilder.DropTable(
                name: "sessions");

            migrationBuilder.DropTable(
                name: "terms");

            migrationBuilder.DropTable(
                name: "departments");

            migrationBuilder.DropTable(
                name: "staff_To_Teacher_Id_Generators");

            migrationBuilder.DropTable(
                name: "subjects");

            migrationBuilder.DropTable(
                name: "students");

            migrationBuilder.DropTable(
                name: "staffs");

            migrationBuilder.DropTable(
                name: "schools_branch");

            migrationBuilder.DropTable(
                name: "staff_Categories");

            migrationBuilder.DropTable(
                name: "schools");

            migrationBuilder.DropTable(
                name: "manager_Details");

            migrationBuilder.DropTable(
                name: "owner_Assistant_Details");

            migrationBuilder.DropTable(
                name: "owner_Details");

            migrationBuilder.DropTable(
                name: "school_Open_Date");
        }
    }
}
