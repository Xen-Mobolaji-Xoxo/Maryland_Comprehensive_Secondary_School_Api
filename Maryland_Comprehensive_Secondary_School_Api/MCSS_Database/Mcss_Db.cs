using Maryland_Comprehensive_Secondary_School_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Maryland_Comprehensive_Secondary_School_Api.MCSS_Database
{
    public class Mcss_Db : DbContext
    {
        public Mcss_Db(DbContextOptions<Mcss_Db> options) : base(options)
        {
            
        }
        public DbSet<Activity_Control_Log> activity_Control_Logs { get; set; }
        public DbSet<Activity_Control_Trigger> activity_Control_Triggers { get; set; }
        public DbSet<Class_Details> class_Details { get; set; }
        public DbSet<Class_Session_And_Term> class_Session_And_Terms { get; set; }
        public DbSet<Class_Term_Subject_Report> class_Term_Subject_Reports { get; set; }
        public DbSet<Continuous_Assessment> continuous_Assessment { get; set;}
        public DbSet<Department> departments { get; set; }
        public DbSet<Department_Subject_Teacher> department_Subject_Teachers { get; set; }
        public DbSet<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration> eCC_Leader_To_Student_ExtraCurricular_Activity_Registrations { get; set; }
        public DbSet<Exam> exams { get; set; }
        public DbSet<Exam_Report> exams_report { get; set;}
        public DbSet<ExtraCurricular> extraCurriculars { get; set; }
        public DbSet<ExtraCurricular_Leader_To_Student_Report> extraCurricular_Leader_To_Student_Reports { get; set; }
        public DbSet<ExtraCurricular_Leadership_Assignment> extraCurricular_Leadership_Assignments { get; set; }
        public DbSet<Manager_Details> manager_Details { get; set; }
        public DbSet<Owner_Assistant_Details> owner_Assistant_Details { get; set; }
        public DbSet<Owner_Details> owner_Details { get; set; }
        public DbSet<Parent> parents { get; set; }
        public DbSet<Registered_Student_Parents> Registered_Student_Parents { get; set; }
        public DbSet<Registered_Parent_Students> Registered_Parent_Students { get; set; }
        public DbSet<School> schools { get; set; }
        public DbSet<School_Branch> schools_branch { get; set;}
        public DbSet<School_Continuous_Assessment_Report> school_Continuous_Assessment_Reports { get; set; }
        public DbSet<School_Exam_Report> school_Exam_Reports { get; set; }
        public DbSet<School_Open_Date> school_Open_Date { get; set; }
        public DbSet<School_Overall_Class_Session_And_Term_Subject_Report> school_Overall_Class_Session_AndTerm_Subject_Reports { get; set; }
        public DbSet<School_Overall_Class_Term_Subject_Report> school_Overall_Class_Term_Subject_Reports { get; set; }
        public DbSet<Session> sessions { get; set; }
        public DbSet<Staff> staffs { get; set; }
        public DbSet<Staff_Category> staff_Categories { get; set; }
        public DbSet<Staff_Id_To_Ecc_Co_Leader_Id_Generation> staff_Id_To_Ecc_Co_Leader_Id_Generations { get; set; }
        public DbSet<Staff_Id_To_Ecc_Leader_Id_Generation> staff_Id_To_Ecc_Leader_Id_Generations { get; set; }
        public DbSet<Staff_To_Teacher_Id_Generation> staff_To_Teacher_Id_Generations { get; set; }
        public DbSet<Staff_To_Principal_Id_Generation> staff_To_Principal_Id_Generations { get; set; }
        public DbSet<Staff_To_Vice_Principal_Id_Generation> staff_To_Vice_Principal_Id_Generations { get; set; }
        public DbSet<Status> statuses { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<Student_Id_To_Ecc_Co_Leader_Id_Generation> student_Id_To_Ecc_Co_Leader_Id_Generations { get; set; }
        public DbSet<Student_Id_To_Ecc_Leader_Id_Generation> student_Id_To_Ecc_Leader_Id_Generations { get; set; }
        public DbSet<Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation> student_Id_To_Ecc_Team_Captain_Assistant_Id_Generations { get; set; }
        public DbSet<Student_Id_To_Ecc_Team_Captain_Id_Generation> student_Id_To_Ecc_Team_Captain_Id_Generations { get; set; }
        public DbSet<Student_Subject_Replacement_Request> student_Subject_Replacement_Requests { get; set; }
        public DbSet<Student_Subject_Withdrawal_Request> student_Subject_Withdrawal_Requests { get; set; }
        public DbSet<Student_To_Parent_Registration> student_To_Parent_Registrations { get; set; }
        public DbSet<Subject> subjects { get; set; }
        public DbSet<Teacher_Continuous_Assessment_Report> teacher_Continuous_Assessment_Reports { get; set; }
        public DbSet<Teacher_To_Stud_Class_And_Dept_Reg> teacher_To_Stud_Class_And_Dept_Regs { get; set; }
        public DbSet<Term> terms { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Activity_Control_Log>().HasKey(acl=> acl.Activity_Control_Log_Id);
            modelBuilder.Entity<Activity_Control_Log>().Property(acl=> acl.Activity_Control_Log_Id).UseIdentityColumn(0,1);
            modelBuilder.Entity<Activity_Control_Log>().HasOne(acl => acl.Activity_Control_Trigger).WithMany(act => act.Activity_Control_Log).HasForeignKey(acl => acl.Activity_Control_Trigger_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Activity_Control_Trigger>().HasKey(act=> act.Activity_Control_Trigger_Id);
            modelBuilder.Entity<Activity_Control_Trigger>().Property(act=> act.Activity_Control_Trigger_Id).UseIdentityColumn(5,1);
            modelBuilder.Entity<Class_Details>().HasKey(cd => cd.Class_Id);
            modelBuilder.Entity<Class_Details>().Property(cd=> cd.Class_Id).UseIdentityColumn(10,1);
            modelBuilder.Entity<Class_Session_And_Term>().HasKey(cst => cst.CST_Id);
            modelBuilder.Entity<Class_Session_And_Term>().Property(cst => cst.CST_Id).UseIdentityColumn(15,1);
            modelBuilder.Entity<Class_Session_And_Term>().HasAlternateKey(cst => new { cst.Class_Id, cst.Session_Id, cst.Term_Id });
            modelBuilder.Entity<Class_Session_And_Term>().HasOne(cst => cst.class_Details).WithMany(cd => cd.Class_Session_And_Terms).HasForeignKey(cst => cst.Class_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Session_And_Term>().HasOne(cst => cst.Terms).WithMany(T => T.Class_Session_And_Terms).HasForeignKey(cst => cst.Term_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Session_And_Term>().HasOne(cst => cst.Sessions).WithMany(S => S.Class_Session_And_Terms).HasForeignKey(cst => cst.Session_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasKey(CTSR => CTSR.CTSR_Id);
            modelBuilder.Entity<Class_Term_Subject_Report>().Property(CTSR => CTSR.CTSR_Id).UseIdentityColumn(20,1);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasOne(CTSR => CTSR.Class_Session_And_Term).WithMany(CST => CST.Class_Term_Subject_Reports).HasForeignKey(CTSR => CTSR.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasOne(CTSR => CTSR.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.Class_Term_Subject_Reports).HasForeignKey(CTSR => CTSR.TTSCDG_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasOne(CTSR => CTSR.Teacher_Continuous_Assessment_Report).WithMany(TCAR => TCAR.Class_Term_Subject_Reports).HasForeignKey(CTSR => CTSR.TCAR_One_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasOne(CTSR => CTSR.Teacher_Continuous_Assessment_Report).WithMany(TCAR => TCAR.Class_Term_Subject_Reports).HasForeignKey(CTSR => CTSR.TCAR_Two_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasOne(CTSR => CTSR.Exam_Report).WithMany(ER => ER.Class_Term_Subject_Reports).HasForeignKey(CTSR => CTSR.Exam_Report_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasOne(CTSR => CTSR.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).WithMany(ECCLTS => ECCLTS.Class_Term_Subject_Reports).HasForeignKey(CTSR => CTSR.ECCLTS_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasOne(CTSR => CTSR.ExtraCurricular_Leader_To_Student_Report).WithMany(ECLR => ECLR.Class_Term_Subject_Reports).HasForeignKey(CTSR => CTSR.ECLR_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().HasOne(CTSR => CTSR.ExtraCurricular_Leadership_Assignment).WithMany(ECLA => ECLA.Class_Term_Subject_Reports).HasForeignKey(CTSR => CTSR.ECLA_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Class_Term_Subject_Report>().Property(CTSR => CTSR.Term_Subject_Total_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<Continuous_Assessment>().HasKey(CA=> CA.CA_Id);
            modelBuilder.Entity<Continuous_Assessment>().Property(CA => CA.CA_Id).UseIdentityColumn(25, 1);
            modelBuilder.Entity<Continuous_Assessment>().HasOne(CA => CA.Class_Session_And_Term).WithMany(CSAT => CSAT.Continuous_Assessment).HasForeignKey(CA => CA.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Department>().HasKey(D => D.Department_Id);
            modelBuilder.Entity<Department>().Property(D => D.Department_Id).UseIdentityColumn(30, 1);
            modelBuilder.Entity<Department_Subject_Teacher>().HasKey(DST=> DST.Dept_Subj_Id);
            modelBuilder.Entity<Department_Subject_Teacher>().HasAlternateKey(DST => new { DST.Subject_Id, DST.Teacher_Id, DST.Department_Id });
            modelBuilder.Entity<Department_Subject_Teacher>().Property(DST => DST.Dept_Subj_Id).UseIdentityColumn(35, 1);
            modelBuilder.Entity<Department_Subject_Teacher>().HasOne(DST => DST.Departments).WithMany(D => D.Department_Subject_Teachers).HasForeignKey(DST => DST.Department_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Department_Subject_Teacher>().HasOne(DST => DST.Subjects).WithMany(S => S.Department_Subject_Teachers).HasForeignKey(DST => DST.Subject_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Department_Subject_Teacher>().HasOne(DST => DST.Staff_To_Teacher_Id_Generation).WithMany(STTIG => STTIG.Department_Subject_Teachers).HasForeignKey(DST => DST.Teacher_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasKey(ECCLTS => ECCLTS.ECCLTS_Id);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasAlternateKey(ECCLTS => new {ECCLTS.ECC_Leader_Id, ECCLTS.Student_Id});
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().Property(ECCLTS => ECCLTS.ECCLTS_Id).UseIdentityColumn(40, 1);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasOne( ECCLTS => ECCLTS.Class_Session_And_Term).WithMany(CSAT => CSAT.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).HasForeignKey(ECCLTS => ECCLTS.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasOne(ECCLTS => ECCLTS.ExtraCurricular_Leadership_Assignment).WithMany(ECLA => ECLA.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).HasForeignKey(ECCLTS => ECCLTS.ECC_Leader_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasOne(ECCLTS => ECCLTS.Student).WithMany(STU => STU.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).HasForeignKey(ECCLTS=> ECCLTS.Student_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasOne(ECCLTS => ECCLTS.Staff_Id_To_Ecc_Leader_Id_Generation).WithMany(STAITEC => STAITEC.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).HasForeignKey(ECCLTS => ECCLTS.ECC_Leader_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasOne(ECCLTS => ECCLTS.Student_Id_To_Ecc_Leader_Id_Generation).WithMany(STUITEC => STUITEC.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).HasForeignKey(ECCLTS => ECCLTS.ECC_Leader_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasOne(ECCLTS => ECCLTS.Status).WithMany(STAT => STAT.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).HasForeignKey(ECCLTS => ECCLTS.ECC_Leader_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>().HasOne(ECCLTS => ECCLTS.Status).WithMany(STAT => STAT.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).HasForeignKey(ECCLTS => ECCLTS.Student_To_ECC_Leader_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Exam>().HasKey(E => E.Exam_Id);
            modelBuilder.Entity<Exam>().Property(E => E.Exam_Id).UseIdentityColumn(45, 1);
            modelBuilder.Entity<Exam>().HasOne(E => E.Class_Session_And_Term).WithMany(CST => CST.Exam).HasForeignKey(E => E.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Exam_Report>().HasKey(ER => ER.Exam_Report_Id);
            modelBuilder.Entity<Exam_Report>().Property(ER => ER.Exam_Report_Id).UseIdentityColumn(50, 1);
            modelBuilder.Entity<Exam_Report>().HasOne(ER => ER.Exam).WithMany(E => E.Exam_Report).HasForeignKey(ER => ER.Exam_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Exam_Report>().HasOne(ER => ER.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.Exam_Report).HasForeignKey(ER => ER.TTSCDG_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Exam_Report>().Property(ER => ER.Student_Exam_Score_60).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<ExtraCurricular>().HasKey(EC => EC.ECC_Id);
            modelBuilder.Entity<ExtraCurricular>().Property(EC => EC.ECC_Id).UseIdentityColumn(55, 1);
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().HasKey(ECLR => ECLR.ECLR_Id);
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().Property(ECLR => ECLR.ECLR_Id).UseIdentityColumn(60, 1);
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().HasOne(ECLR => ECLR.Class_Session_And_Term).WithMany(CST => CST.ExtraCurricular_Leader_To_Student_Report).HasForeignKey(ECLR => ECLR.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().HasOne(ECLR => ECLR.ExtraCurricular_Leadership_Assignment).WithMany(ECLA => ECLA.ExtraCurricular_Leader_To_Student_Report).HasForeignKey(ECLR => ECLR.ECLR_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().HasOne(ECLR => ECLR.ECC_Leader_To_Student_ExtraCurricular_Activity_Registration).WithMany(ECCLTS => ECCLTS.ExtraCurricular_Leader_To_Student_Report).HasForeignKey(ECLR => ECLR.ECCLTS_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().Property(ECLR => ECLR.Student_Performance_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().Property(ECLR => ECLR.Student_Resolve_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().Property(ECLR => ECLR.Student_Participation_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().Property(ECLR => ECLR.Student_Attendance_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().Property(ECLR => ECLR.Student_ExtraCurricular_Average_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<ExtraCurricular_Leader_To_Student_Report>().Property(ECLR => ECLR.Total_Awards).HasColumnType("decimal(5,0)");
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasKey(ECLA => ECLA.ECLA_Id);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().Property(ECLA => ECLA.ECLA_Id).UseIdentityColumn(65, 1);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.Status).WithMany(STAT => STAT.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.Set_Representatives_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.Status).WithMany(STAT => STAT.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.Admin_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.Staff_Id_To_Ecc_Leader_Id_Generation).WithMany(SITEL => SITEL.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.ECC_Leader_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.Student_Id_To_Ecc_Leader_Id_Generation).WithMany(SITEL => SITEL.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.ECC_Leader_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.Staff_Id_To_Ecc_Co_Leader_Id_Generation).WithMany(SITECL => SITECL.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.ECC_Co_Leader_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.Student_Id_To_Ecc_Co_Leader_Id_Generation).WithMany(SITECL => SITECL.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.ECC_Co_Leader_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.Student_Id_To_Ecc_Team_Captain_Id_Generation).WithMany(SITETC => SITETC.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.ECC_Student_Team_Captain_Assistant_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation).WithMany(SITETCA => SITETCA.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.ECC_Leader_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExtraCurricular_Leadership_Assignment>().HasOne(ECLA => ECLA.ExtraCurricular).WithMany(EC => EC.ExtraCurricular_Leadership_Assignment).HasForeignKey(ECLA => ECLA.ECC_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Manager_Details>().HasKey(MD => MD.Manager_Id);
            modelBuilder.Entity<Manager_Details>().Property(MD => MD.Manager_Id).UseIdentityColumn(70, 1);
            modelBuilder.Entity<Manager_Details>().Property(MD => MD.Manager_Age).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<Manager_Details>().Property(MD => MD.Manager_Home_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Manager_Details>().Property(MD => MD.Manager_Work_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Manager_Details>().Property(MD => MD.Manager_Nin).HasColumnType("decimal(11,0)");
            modelBuilder.Entity<Owner_Assistant_Details>().HasKey(OAD => OAD.Owner_Assistant_Id);
            modelBuilder.Entity<Owner_Assistant_Details>().Property(OAD => OAD.Owner_Assistant_Id).UseIdentityColumn(75, 1);
            modelBuilder.Entity<Owner_Assistant_Details>().Property(OAD => OAD.Owner_Assistant_Id);
            modelBuilder.Entity<Owner_Assistant_Details>().Property(OAD => OAD.Owner_Assistant_Nin).HasColumnType("decimal(11,0)");
            modelBuilder.Entity<Owner_Assistant_Details>().Property(OAD => OAD.Owner_Assistant_Age).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<Owner_Assistant_Details>().Property(OAD => OAD.Owner_Assistant_Home_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Owner_Assistant_Details>().Property(OAD => OAD.Owner_Assistant_Work_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Owner_Details>().HasKey(OD => OD.Owner_Id);
            modelBuilder.Entity<Owner_Details>().Property(OD => OD.Owner_Id).UseIdentityColumn(80, 1);
            modelBuilder.Entity<Owner_Details>().Property(OD => OD.Owner_Nin).HasColumnType("decimal(11,0)");
            modelBuilder.Entity<Owner_Details>().Property(OD => OD.Owner_Age).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<Owner_Details>().Property(OD => OD.Owner_Home_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Owner_Details>().Property(OD => OD.Owner_Work_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Parent>().HasKey(P => P.Parent_Id);
            modelBuilder.Entity<Parent>().Property(P => P.Parent_Id).UseIdentityColumn(85, 1);
            modelBuilder.Entity<Parent>().HasOne(P => P.School_Branch).WithMany(SB => SB.Parent).HasForeignKey(P => P.Parent_School_Branch_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Parent>().Property(p => p.Parent_Home_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Parent>().Property(p => p.Parent_Work_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Parent>().Property(p => p.Parent_Nin).HasColumnType("decimal(11,0)");
            modelBuilder.Entity<Registered_Parent_Students>().HasKey(RPS => RPS.RPS_Id);
            modelBuilder.Entity<Registered_Parent_Students>().Property(RPS => RPS.RPS_Id).UseIdentityColumn(210, 1);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Parent).WithMany(P => P.Registered_Parent_Students).HasForeignKey(RPS => RPS.Parent_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.STPR_One_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.STPR_Two_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.STPR_Three_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.STPR_Four_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.STPR_Five_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.Student_One_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.Student_Two_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.Student_Three_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.Student_Four_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Parent_Students>().HasOne(RPS => RPS.Student).WithMany(STPR => STPR.Registered_Parent_Students).HasForeignKey(RPS => RPS.Student_Five_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasKey(RSP => RSP.RSP_Id);
            modelBuilder.Entity<Registered_Student_Parents>().Property(RSP => RSP.RSP_Id).UseIdentityColumn(215, 1);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Student).WithMany(STUD => STUD.Registered_Student_Parents).HasForeignKey(RSP => RSP.Student_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Student_Parents).HasForeignKey(RSP => RSP.STPR_One_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Student_Parents).HasForeignKey(RSP => RSP.STPR_Two_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Student_Parents).HasForeignKey(RSP => RSP.STPR_Three_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Student_Parents).HasForeignKey(RSP => RSP.STPR_Four_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Student_To_Parent_Registration).WithMany(STPR => STPR.Registered_Student_Parents).HasForeignKey(RSP => RSP.STPR_Five_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Parent).WithMany(P => P.Registered_Student_Parents).HasForeignKey(RSP => RSP.Parent_One_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Parent).WithMany(P => P.Registered_Student_Parents).HasForeignKey(RSP => RSP.Parent_Two_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Parent).WithMany(P => P.Registered_Student_Parents).HasForeignKey(RSP => RSP.Parent_Three_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Parent).WithMany(P => P.Registered_Student_Parents).HasForeignKey(RSP => RSP.Parent_Four_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Registered_Student_Parents>().HasOne(RSP => RSP.Parent).WithMany(P => P.Registered_Student_Parents).HasForeignKey(RSP => RSP.Parent_Five_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School>().HasKey(S => S.School_Id);
            modelBuilder.Entity<School>().Property(S => S.School_Id).UseIdentityColumn(90, 1);
            modelBuilder.Entity<School>().HasOne(S => S.Owner_Details).WithMany(OD => OD.School).HasForeignKey(S => S.School_Owner_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School>().HasOne(S => S.Manager_Details).WithMany(MD => MD.School).HasForeignKey(S => S.School_Manager_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School>().HasOne(S => S.Owner_Assistant_Details).WithMany(OAD => OAD.School).HasForeignKey(S => S.School_Owner_Assistant_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School>().HasOne(S => S.School_Open_Date).WithMany(SOD => SOD.School).HasForeignKey(S => S.School_Open_Date_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School>().Property(S => S.School_Phone_Number_One).HasColumnType("decimal(11,0)");
            modelBuilder.Entity<School>().Property(S => S.School_Phone_Number_Two).HasColumnType("decimal(11,0)");
            modelBuilder.Entity<School_Branch>().HasKey(SB => SB.School_Branch_Id);
            modelBuilder.Entity<School_Branch>().Property(SB => SB.School_Branch_Id).UseIdentityColumn(95, 1);
            modelBuilder.Entity<School_Branch>().HasOne(SB => SB.School_Open_Date).WithMany(SOD => SOD.School_Branch).HasForeignKey(SB => SB.School_Branch_Open_Date_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Branch>().HasOne(SB => SB.School).WithMany(S => S.School_Branch).HasForeignKey(SB => SB.School_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Continuous_Assessment_Report>().HasKey(SCAR => SCAR.SCAR_Id);
            modelBuilder.Entity<School_Continuous_Assessment_Report>().Property(SCAR => SCAR.SCAR_Id).UseIdentityColumn(100,1);
            modelBuilder.Entity<School_Continuous_Assessment_Report>().HasOne(STPR => STPR.Teacher_Continuous_Assessment_Report).WithMany(TCAR => TCAR.School_Continuous_Assessment_Report).HasForeignKey(SCAR => SCAR.TCAR_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Continuous_Assessment_Report>().HasOne(STPR => STPR.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.School_Continuous_Assessment_Report).HasForeignKey(SCAR => SCAR.TTSCDG_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Continuous_Assessment_Report>().HasOne(STPR => STPR.Class_Session_And_Term).WithMany(CST => CST.School_Continuous_Assessment_Report).HasForeignKey(SCAR => SCAR.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Continuous_Assessment_Report>().HasOne(STPR => STPR.Registered_Student_Parents).WithMany(RSP => RSP.School_Continuous_Assessment_Report).HasForeignKey(SCAR => SCAR.RSP_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Continuous_Assessment_Report>().Property(SCAR => SCAR.Class_Work_Score_40).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Continuous_Assessment_Report>().Property(SCAR => SCAR.Assignment_Score_40).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Continuous_Assessment_Report>().Property(SCAR => SCAR.Test_Score_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Continuous_Assessment_Report>().Property(SCAR => SCAR.CA_Score_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Exam_Report>().HasKey(SER => SER.School_Exam_Report_Id);
            modelBuilder.Entity<School_Exam_Report>().Property(SER => SER.School_Exam_Report_Id).UseIdentityColumn(105, 1);
            modelBuilder.Entity<School_Exam_Report>().HasOne(SER => SER.Class_Session_And_Term).WithMany(CST => CST.School_Exam_Report).HasForeignKey(SER => SER.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Exam_Report>().HasOne(SER => SER.Exam_Report).WithMany(CST => CST.School_Exam_Report).HasForeignKey(SER => SER.Exam_Report_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Exam_Report>().HasOne(SER => SER.Registered_Student_Parents).WithMany(RSP => RSP.School_Exam_Report).HasForeignKey(SER => SER.RSP_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Exam_Report>().HasOne(SER => SER.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.School_Exam_Report).HasForeignKey(SER => SER.TTSCDG_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Exam_Report>().Property(SER => SER.Exam_Student_Score_60).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Open_Date>().HasKey(SOD => SOD.School_Open_Date_Id);
            modelBuilder.Entity<School_Open_Date>().Property(SOD => SOD.School_Open_Date_Id).UseIdentityColumn(110, 1);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().HasKey(SOCSTSR => SOCSTSR.SOCSTSR_Id);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.SOCSTSR_Id).UseIdentityColumn(115, 1);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().HasOne(SOCSTSR => SOCSTSR.Class_Session_And_Term).WithMany(CST => CST.School_Overall_Class_Session_And_Term_Subject_Report).HasForeignKey(SOCSTSR => SOCSTSR.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().HasOne(SOCSTSR => SOCSTSR.Registered_Student_Parents).WithMany(RSP => RSP.School_Overall_Class_Session_And_Term_Subject_Report).HasForeignKey(SOCSTSR => SOCSTSR.RSP_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().HasOne(SOCSTSR => SOCSTSR.Class_Term_Subject_Report).WithMany(CTSR => CTSR.School_Overall_Class_Session_And_Term_Subject_Report).HasForeignKey(SOCSTSR => SOCSTSR.CTSR_One_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().HasOne(SOCSTSR => SOCSTSR.Class_Term_Subject_Report).WithMany(CTSR => CTSR.School_Overall_Class_Session_And_Term_Subject_Report).HasForeignKey(SOCSTSR => SOCSTSR.CTSR_Two_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().HasOne(SOCSTSR => SOCSTSR.Class_Term_Subject_Report).WithMany(CTSR => CTSR.School_Overall_Class_Session_And_Term_Subject_Report).HasForeignKey(SOCSTSR => SOCSTSR.CTSR_Three_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().HasOne(SOCSTSR => SOCSTSR.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.School_Overall_Class_Session_And_Term_Subject_Report).HasForeignKey(SOCSTSR => SOCSTSR.TTSCDG_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.Exam_Student_Score_One_60).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.Exam_Student_Score_Two_60).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.Exam_Student_Score_Three_60).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN1_CA_Score_One_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN1_CA_Score_Two_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN2_CA_Score_One_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN2_CA_Score_Two_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN3_CA_Score_One_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN3_CA_Score_Two_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN1_Subject_Total_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN2_Subject_Total_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN3_Subject_Total_score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN1_Student_ExtraCurricular_Activity_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN2_Student_ExtraCurricular_Activity_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN3_Student_ExtraCurricular_Activity_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN1_Total_Awards).HasColumnType("decimal(5,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN2_Total_Awards).HasColumnType("decimal(5,0)");
            modelBuilder.Entity<School_Overall_Class_Session_And_Term_Subject_Report>().Property(SOCSTSR => SOCSTSR.TN3_Total_Awards).HasColumnType("decimal(5,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().HasKey(SOCTSR => SOCTSR.SOCTSR_Id);
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.SOCTSR_Id).UseIdentityColumn(120, 1);
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().HasOne(SOCTSR => SOCTSR.Class_Term_Subject_Report).WithMany(CTSR => CTSR.school_Overall_Class_Term_Subject_Report).HasForeignKey(SOCTSR => SOCTSR.CTSR_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().HasOne(SOCTSR => SOCTSR.Class_Session_And_Term).WithMany(CST => CST.school_Overall_Class_Term_Subject_Report).HasForeignKey(SOCTSR => SOCTSR.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().HasOne(SOCTSR => SOCTSR.Registered_Student_Parents).WithMany(RSP => RSP.school_Overall_Class_Term_Subject_Report).HasForeignKey(SOCTSR => SOCTSR.RSP_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().HasOne(SOCTSR => SOCTSR.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.school_Overall_Class_Term_Subject_Report).HasForeignKey(SOCTSR => SOCTSR.TTSCDG_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Exam_Student_Score_60).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Classwork_Score_One_40).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Assignment_Score_One_40).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Test_Score_One_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.CA_Score_One_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Classwork_Score_Two_40).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Assignment_Score_Two_40).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Test_Score_Two_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.CA_Score_Two_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.ECC_Student_Performance_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.ECC_Student_Resolve_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.ECC_Student_Participation_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.ECC_Student_Attendance_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Term_Student_ExtraCurricular_Activity_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.ECC_Total_Awards).HasColumnType("decimal(5,0)");
            modelBuilder.Entity<School_Overall_Class_Term_Subject_Report>().Property(SOCTSR => SOCTSR.Term_Subject_Total_Score_100).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<Session>().HasKey(SES => SES.Session_Id);
            modelBuilder.Entity<Session>().Property(SES => SES.Session_Id).UseIdentityColumn(125, 1);
            modelBuilder.Entity<Staff>().HasKey(STA => STA.Staff_Id);
            modelBuilder.Entity<Staff>().Property(STA => STA.Staff_Id).UseIdentityColumn(210, 1);
            modelBuilder.Entity<Staff>().HasOne(STA => STA.Staff_Category).WithMany(SC => SC.Staff).HasForeignKey(STA => STA.Staff_Category_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Staff>().HasOne(STA => STA.School_Branch).WithMany(SB => SB.Staff).HasForeignKey(STA => STA.School_Branch_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Staff>().Property(STA => STA.Staff_Age).HasColumnType("decimal(3,0)");
            modelBuilder.Entity<Staff>().Property(STA => STA.Staff_Nin).HasColumnType("decimal(11,0)");
            modelBuilder.Entity<Staff>().Property(STA => STA.Staff_Home_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Staff>().Property(STA => STA.Staff_Work_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Staff>().Property(STA => STA.Staff_Pay_Raise).HasColumnType("decimal(20,2)");
            modelBuilder.Entity<Staff>().Property(STA => STA.Staff_Pay_Cut).HasColumnType("decimal(20,2)");
            modelBuilder.Entity<Staff>().Property(STA => STA.Staff_Pay).HasColumnType("decimal(20,2)");
            modelBuilder.Entity<Staff_Category>().HasKey(SC => SC.Staff_Category_Id);
            modelBuilder.Entity<Staff_Category>().Property(SC => SC.Staff_Category_Id).UseIdentityColumn(130, 1);
            modelBuilder.Entity<Staff_Category>().Property(SC => SC.All_Staff_Category_Raise).HasColumnType("decimal(20,2)");
            modelBuilder.Entity<Staff_Category>().Property(SC => SC.All_Staff_Category_Cut).HasColumnType("decimal(20,2)");
            modelBuilder.Entity<Staff_Category>().Property(SC => SC.Staff_Category_Pay).HasColumnType("decimal(20,2)");
            modelBuilder.Entity<Staff_Id_To_Ecc_Co_Leader_Id_Generation>().HasKey(ECLI => ECLI.ECC_Co_Leader_Id);
            modelBuilder.Entity<Staff_Id_To_Ecc_Co_Leader_Id_Generation>().Property(ECLI => ECLI.ECC_Co_Leader_Id).UseIdentityColumn(135, 1);
            modelBuilder.Entity<Staff_Id_To_Ecc_Co_Leader_Id_Generation>().HasOne(SITECL => SITECL.Staff).WithMany(STAF => STAF.Staff_Id_To_Ecc_Co_Leader_Id_Generation).HasForeignKey(SITECL => SITECL.Staff_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Staff_Id_To_Ecc_Leader_Id_Generation>().HasKey(ELI => ELI.ECC_Leader_Id);
            modelBuilder.Entity<Staff_Id_To_Ecc_Leader_Id_Generation>().Property(ELI => ELI.ECC_Leader_Id).UseIdentityColumn(135, 1);
            modelBuilder.Entity<Staff_Id_To_Ecc_Leader_Id_Generation>().HasOne(SITEL => SITEL.Staff).WithMany(STAF => STAF.Staff_Id_To_Ecc_Leader_Id_Generation).HasForeignKey(SITEL => SITEL.Staff_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Staff_To_Principal_Id_Generation>().HasKey(STP => STP.Principal_Id);
            modelBuilder.Entity<Staff_To_Principal_Id_Generation>().Property(STP => STP.Principal_Id).UseIdentityColumn(225, 1);
            modelBuilder.Entity<Staff_To_Principal_Id_Generation>().HasOne(STP => STP.Staff).WithMany(STAF => STAF.Staff_To_Principal_Id_Generation).HasForeignKey(STP => STP.Staff_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Staff_To_Principal_Id_Generation>().HasOne(STP => STP.School_Branch).WithMany(SB => SB.Staff_To_Principal_Id_Generation).HasForeignKey(STP => STP.School_Branch_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Staff_To_Teacher_Id_Generation>().HasKey(STT => STT.Teacher_Id);
            modelBuilder.Entity<Staff_To_Teacher_Id_Generation>().Property(STT => STT.Teacher_Id).UseIdentityColumn(140, 1);
            modelBuilder.Entity<Staff_To_Teacher_Id_Generation>().HasOne(STT => STT.Staff).WithMany(STAF => STAF.Staff_To_Teacher_Id_Generation).HasForeignKey(STT => STT.Staff_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Staff_To_Vice_Principal_Id_Generation>().HasKey(STVP => STVP.Vice_Principal_Id);
            modelBuilder.Entity<Staff_To_Vice_Principal_Id_Generation>().Property(STVP => STVP.Vice_Principal_Id).UseIdentityColumn(225, 1);
            modelBuilder.Entity<Staff_To_Vice_Principal_Id_Generation>().HasOne(STVP => STVP.Staff).WithMany(STAF => STAF.Staff_To_Vice_Principal_Id_Generation).HasForeignKey(STVP => STVP.Staff_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Staff_To_Vice_Principal_Id_Generation>().HasOne(STVP => STVP.School_Branch).WithMany(SB => SB.Staff_To_Vice_Principal_Id_Generation).HasForeignKey(STVP => STVP.School_Branch_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Status>().HasKey(STA => STA.Status_Id);
            modelBuilder.Entity<Status>().Property(STA => STA.Status_Id).UseIdentityColumn(145, 1);
            modelBuilder.Entity<Student>().HasKey(STU => STU.Student_Id);
            modelBuilder.Entity<Student>().Property(STU => STU.Student_Id).UseIdentityColumn(150, 1);
            modelBuilder.Entity<Student>().HasOne(STU => STU.School_Branch).WithMany(SB => SB.Student).HasForeignKey(STU => STU.School_Branch_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student>().Property(STU => STU.Student_Phone_Number).HasColumnType("decimal(14,0)");
            modelBuilder.Entity<Student_Id_To_Ecc_Co_Leader_Id_Generation>().HasKey(SITECL => SITECL.ECC_Co_Leader_Id);
            modelBuilder.Entity<Student_Id_To_Ecc_Co_Leader_Id_Generation>().Property(SITECL => SITECL.ECC_Co_Leader_Id).UseIdentityColumn(155,1);
            modelBuilder.Entity<Student_Id_To_Ecc_Co_Leader_Id_Generation>().HasOne(SITECL => SITECL.Student).WithMany(STUD => STUD.Student_Id_To_Ecc_Co_Leader_Id_Generation).HasForeignKey(SITECL => SITECL.Student_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Id_To_Ecc_Leader_Id_Generation>().HasKey(SITEL => SITEL.ECC_Leader_Id);
            modelBuilder.Entity<Student_Id_To_Ecc_Leader_Id_Generation>().Property(SITEL => SITEL.ECC_Leader_Id).UseIdentityColumn(160, 1);
            modelBuilder.Entity<Student_Id_To_Ecc_Leader_Id_Generation>().HasOne(SITEL => SITEL.Student).WithMany(STUD => STUD.Student_Id_To_Ecc_Leader_Id_Generation).HasForeignKey(SITEL => SITEL.Student_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation>().HasKey(SITETCA => SITETCA.ECC_Team_Captain_Assistant_Id);
            modelBuilder.Entity<Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation>().Property(SITETCA => SITETCA.ECC_Team_Captain_Assistant_Id).UseIdentityColumn(165, 1);
            modelBuilder.Entity<Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation>().HasOne(SITETCA => SITETCA.Student).WithMany(STUD => STUD.Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation).HasForeignKey(SITETCA => SITETCA.Student_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Id_To_Ecc_Team_Captain_Id_Generation>().HasKey(SITETC => SITETC.ECC_Team_Captain_Id);
            modelBuilder.Entity<Student_Id_To_Ecc_Team_Captain_Id_Generation>().Property(SITETC => SITETC.ECC_Team_Captain_Id).UseIdentityColumn(170, 1);
            modelBuilder.Entity<Student_Id_To_Ecc_Team_Captain_Id_Generation>().HasOne(SITETC => SITETC.Student).WithMany(STUD => STUD.Student_Id_To_Ecc_Team_Captain_Id_Generation).HasForeignKey(SITETC => SITETC.Student_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Subject_Replacement_Request>().HasKey(SSRR => SSRR.Subj_Replacement_Request_Id);
            modelBuilder.Entity<Student_Subject_Replacement_Request>().Property(SSRR => SSRR.Subj_Replacement_Request_Id).UseIdentityColumn(175, 1);
            modelBuilder.Entity<Student_Subject_Replacement_Request>().HasOne(SSRR => SSRR.Status).WithMany(STAT => STAT.Student_Subject_Replacement_Request).HasForeignKey(SSRR => SSRR.Admin_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Subject_Replacement_Request>().HasOne(SSRR => SSRR.Status).WithMany(STAT => STAT.Student_Subject_Replacement_Request).HasForeignKey(SSRR => SSRR.Student_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Subject_Replacement_Request>().HasOne(SSRR => SSRR.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.Student_Subject_Replacement_Request).HasForeignKey(SSRR => SSRR.TTSCDG_Id_To_Remove).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Subject_Replacement_Request>().HasOne(SSRR => SSRR.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.Student_Subject_Replacement_Request).HasForeignKey(SSRR => SSRR.TTSCDG_Id_To_Add).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Subject_Withdrawal_Request>().HasKey(SSWR => SSWR.Withdrawal_Request_Id);
            modelBuilder.Entity<Student_Subject_Withdrawal_Request>().Property(SSWR => SSWR.Withdrawal_Request_Id).UseIdentityColumn(180, 1);
            modelBuilder.Entity<Student_Subject_Withdrawal_Request>().HasOne(SSWR => SSWR.Status).WithMany(STAT => STAT.Student_Subject_Withdrawal_Request).HasForeignKey(SSWR => SSWR.Admin_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Subject_Withdrawal_Request>().HasOne(SSWR => SSWR.Status).WithMany(STAT => STAT.Student_Subject_Withdrawal_Request).HasForeignKey(SSWR => SSWR.Student_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_Subject_Withdrawal_Request>().HasOne(SSWR => SSWR.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.Student_Subject_Withdrawal_Request).HasForeignKey(SSWR => SSWR.TTSCDG_Id_To_Drop).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_To_Parent_Registration>().HasKey(STPR => STPR.STPR_Id);
            modelBuilder.Entity<Student_To_Parent_Registration>().HasAlternateKey(STPR => new { STPR.Student_Id, STPR.Parent_Id});
            modelBuilder.Entity<Student_To_Parent_Registration>().Property(STPR => STPR.STPR_Id).UseIdentityColumn(185, 1);
            modelBuilder.Entity<Student_To_Parent_Registration>().HasOne(STPR => STPR.Class_Session_And_Term).WithMany(CST => CST.Student_To_Parent_Registration).HasForeignKey(STPR => STPR.CST_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_To_Parent_Registration>().HasOne(STPR => STPR.Status).WithMany(STAT => STAT.Student_To_Parent_Registration).HasForeignKey(STPR => STPR.Parent_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_To_Parent_Registration>().HasOne(STPR => STPR.Status).WithMany(STAT => STAT.Student_To_Parent_Registration).HasForeignKey(STPR => STPR.Student_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_To_Parent_Registration>().HasOne(STPR => STPR.Student).WithMany(S => S.Student_To_Parent_Registration).HasForeignKey(STPR => STPR.Student_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Student_To_Parent_Registration>().HasOne(STPR => STPR.Parent).WithMany(P => P.Student_To_Parent_Registration).HasForeignKey(STPR => STPR.Parent_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Subject>().HasKey(SUB => SUB.Subject_Id);
            modelBuilder.Entity<Subject>().Property(SUB => SUB.Subject_Id).UseIdentityColumn(190, 1);
            modelBuilder.Entity<Teacher_Continuous_Assessment_Report>().HasKey(TCAR => TCAR.TCAR_Id);
            modelBuilder.Entity<Teacher_Continuous_Assessment_Report>().Property(TCAR => TCAR.TCAR_Id).UseIdentityColumn(195, 1);
            modelBuilder.Entity<Teacher_Continuous_Assessment_Report>().HasOne(TCAR => TCAR.Continuous_Assessment).WithMany(CA => CA.Teacher_Continuous_Assessment_Report).HasForeignKey(TCAR => TCAR.CA_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Teacher_Continuous_Assessment_Report>().HasOne(TCAR => TCAR.Teacher_To_Stud_Class_And_Dept_Reg).WithMany(TTSCDG => TTSCDG.Teacher_Continuous_Assessment_Report).HasForeignKey(TCAR => TCAR.TTSCDG_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Teacher_Continuous_Assessment_Report>().Property(TCAR => TCAR.ClassWork_Score_40).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<Teacher_Continuous_Assessment_Report>().Property(TCAR => TCAR.Assignment_Score_40).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<Teacher_Continuous_Assessment_Report>().Property(TCAR => TCAR.Test_Score_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<Teacher_Continuous_Assessment_Report>().Property(TCAR => TCAR.CA_Score_20).HasColumnType("decimal(2,0)");
            modelBuilder.Entity<Teacher_To_Stud_Class_And_Dept_Reg>().HasKey(TTSCDG => TTSCDG.TTSCDG_Id);
            modelBuilder.Entity<Teacher_To_Stud_Class_And_Dept_Reg>().HasAlternateKey(TTSCDG => new {TTSCDG.Dept_Subj_Id, TTSCDG.Student_Id, TTSCDG.Teacher_Id});
            modelBuilder.Entity<Teacher_To_Stud_Class_And_Dept_Reg>().Property(TTSCDG => TTSCDG.TTSCDG_Id).UseIdentityColumn(200, 1);
            modelBuilder.Entity<Teacher_To_Stud_Class_And_Dept_Reg>().HasOne(TTSCDG => TTSCDG.Department_Subject_Teacher).WithMany(DST => DST.Teacher_To_Stud_Class_And_Dept_Reg).HasForeignKey(TTSCDG => TTSCDG.Dept_Subj_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Teacher_To_Stud_Class_And_Dept_Reg>().HasOne(TTSCDG => TTSCDG.Status).WithMany(STAT => STAT.Teacher_To_Stud_Class_And_Dept_Reg).HasForeignKey(TTSCDG => TTSCDG.Teacher_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Teacher_To_Stud_Class_And_Dept_Reg>().HasOne(TTSCDG => TTSCDG.Status).WithMany(STAT => STAT.Teacher_To_Stud_Class_And_Dept_Reg).HasForeignKey(TTSCDG => TTSCDG.Student_Approval_Status_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Teacher_To_Stud_Class_And_Dept_Reg>().HasOne(TTSCDG => TTSCDG.Staff_To_Teacher_Id_Generation).WithMany(STTIG => STTIG.Teacher_To_Stud_Class_And_Dept_Reg).HasForeignKey(TTSCDG => TTSCDG.Teacher_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Teacher_To_Stud_Class_And_Dept_Reg>().HasOne(TTSCDG => TTSCDG.Student).WithMany(S => S.Teacher_To_Stud_Class_And_Dept_Reg).HasForeignKey(TTSCDG => TTSCDG.Student_Id).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Term>().HasKey(T => T.Term_Id);
            modelBuilder.Entity<Term>().Property(T => T.Term_Id).UseIdentityColumn(205,1);
            base.OnModelCreating(modelBuilder);
        }
    }

}
