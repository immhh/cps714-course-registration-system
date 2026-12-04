using System;
using System.IO;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Sign_In_GUI;

namespace Sign_In_GUI.Tests
{
    [TestClass]
    public class UnitTest1
    {
        private Timetable_Form form;
        [ClassInitialize]
        public static void SetUpBeforeClass(TestContext context)
        {
            Console.WriteLine("@ClassInitialize");

            string dir = Path.Combine(
                Path.GetTempPath(),
                "Sign_In_GUI_tests"
            );
            Directory.CreateDirectory(dir);
            CourseData.DataDirectory = dir;
            Console.WriteLine("XML directory: " + CourseData.DataDirectory);
        }

        [ClassCleanup]
        public static void TearDownAfterClass()
        {
            Console.WriteLine("@ClassCleanup");
        }

        [TestInitialize]
        public void SetUp()
        {
            Console.WriteLine("@TestInitialize");
            CourseData.Load();
            CourseData.Courses.Clear();
            CourseData.Enrollments.Clear();
            Session.Studentname = "1000000";
        }

        [TestCleanup]
        public void TearDown()
        {
            Console.WriteLine("@TestCleanup");
            if (form != null) { form.Close(); form.Dispose(); form = null; }
            CourseData.Courses.Clear();
            CourseData.Enrollments.Clear();
        }

        // temp xml saved 'C:\Users\joann\AppData\Local\Temp\Sign_In_GUI_tests\courses.xml'
        private static void AddCourse(
        string code,
        string name,
        string department,
        string term,
        int year,
        string instructor,
        string day,
        string time,
        string room,
        int capacity,
        int enrolledCount)
        {
            DataRow r = CourseData.Courses.NewRow();

            r["Code"] = code;
            r["Name"] = name;
            r["Department"] = department;
            r["Term"] = term;
            r["Year"] = year;
            r["Instructor"] = instructor;
            r["Day"] = day;
            r["Time"] = time;
            r["Room"] = room;
            r["Capacity"] = capacity;
            r["EnrolledCount"] = enrolledCount;

            CourseData.Courses.Rows.Add(r);
        }

        private static void Enroll(string studentId, string code, string status)
        {
            DataRow r = CourseData.Enrollments.NewRow();

            r["StudentId"] = studentId;
            r["CourseCode"] = code;
            r["Status"] = status;
            r["JoinedAt"] = DateTime.Now;

            CourseData.Enrollments.Rows.Add(r);
        }

        // The constructor calls LoadBlocks(), so set up data BEFORE calling this.
        private Timetable_Form Open()
        {
            form = new Timetable_Form();
            return form;
        }

        private static Timetable_Form.Block Find(Timetable_Form f, string code)
        {
            return f.blocks.Find(b => b.Code == code);
        }

        [TestMethod]
        public void RegisteredCourse_AppearInTimetable() //Registered course is shown
        {
            AddCourse("CS101", "Intro to Programming", "CS",
                      "Fall", 2026, "Dr. Lee", "Mon",
                      "09:00-10:30", "A101", 30, 0);
            Enroll("1000000", "CS101", "Registered"); //Pass in the data to test
            Timetable_Form f = Open();
            Assert.AreEqual(1, f.blocks.Count); //Verify whether it match the expected result on timetable
            Assert.AreEqual("CS101", f.blocks[0].Code);
        }

        [TestMethod]
        public void NormalHours_KeepDefaultRange()          
        {
            //Console.WriteLine("@TestMethod: NormalHours_KeepDefaultRange");
            AddCourse("FIN310", "Financial Markets", "FIN",
                      "Winter", 2027, "Dr. Rossi", "Fri",
                      "09:00-10:30", "E203", 30, 0);
            Enroll("1000000", "FIN310", "Registered");
            Timetable_Form f = Open();
            Assert.AreEqual(8, f.startHour);
            Assert.AreEqual(18, f.endHour);
        }

        [TestMethod]
        public void Hm_FormatsMinutesAsClockTime()                         // Format minutes as a clock time
        {
            Console.WriteLine("@TestMethod: Hm_FormatsMinutesAsClockTime");
            Assert.AreEqual("09:00", Timetable_Form.Hm(540));
            Assert.AreEqual("10:30", Timetable_Form.Hm(630));
            Assert.AreEqual("00:00", Timetable_Form.Hm(0));
        }
    }
    // Unit test for override feacture
    [TestClass]
    public class OverrideTests
    {
        private Override_Form form;
        [ClassInitialize]
        public static void SetUpBeforeClass(TestContext context)
        {
            Console.WriteLine("@ClassInitialize (Override)");
            string dir = Path.Combine(Path.GetTempPath(), "Sign_In_GUI_tests");
            Directory.CreateDirectory(dir);
            CourseData.DataDirectory = dir;
        }

        [TestInitialize]
        public void SetUp()
        {
            Console.WriteLine("@TestInitialize");
            CourseData.Load();
            CourseData.Courses.Clear();
            CourseData.Enrollments.Clear();
        }

        [TestCleanup]
        public void TearDown()
        {
            Console.WriteLine("@TestCleanup");
            if (form != null) { form.Close(); form.Dispose(); form = null; }
            CourseData.Courses.Clear();
            CourseData.Enrollments.Clear();
        }
        [TestMethod]
        public void Form_HasControls_AcceptsInput()
        {
            Console.WriteLine("@TestMethod: Form_HasControls_AcceptsInput");
            form = new Override_Form();

            TextBox id = (TextBox)form.Controls.Find("txtStudentId", true)[0];
            Button btn = (Button)form.Controls.Find("btnApprove", true)[0];

            id.Text = "1000000";
            Assert.AreEqual("1000000", id.Text);
            Assert.IsTrue(btn.Enabled);
        }
        [TestMethod]
        public void ShouldNot_Override_UnknownCourse()
        {
            Console.WriteLine("@TestMethod: ShouldNot_Override_UnknownCourse");
            string msg;
            bool ok = CourseData.OverrideRegister("1000000", "ENG1012", "reason", out msg);

            Assert.IsFalse(ok);
            Assert.IsFalse(string.IsNullOrEmpty(msg));
        }

    }
    // course report
    [TestClass]
    public class CourseReportTests
    {
        private Report_Form form;

        [ClassInitialize]
        public static void SetUpBeforeClass(TestContext context)
        {
            Console.WriteLine("@ClassInitialize (Report)");
            string dir = Path.Combine(Path.GetTempPath(), "Sign_In_GUI_tests");
            Directory.CreateDirectory(dir);
            CourseData.DataDirectory = dir;
        }

        [TestInitialize]
        public void SetUp()
        {
            Console.WriteLine("@TestInitialize");
            CourseData.Load();
            CourseData.Courses.Clear();
            CourseData.Enrollments.Clear();
        }

        [TestCleanup]
        public void TearDown()
        {
            Console.WriteLine("@TestCleanup");
            if (form != null) { form.Close(); form.Dispose(); form = null; }
            CourseData.Courses.Clear();
            CourseData.Enrollments.Clear();
        }       

        private DataView Open()
        {
            form = new Report_Form();
            DataGridView grid = (DataGridView)form.Controls.Find("dgvReport", true)[0];
            return (DataView)grid.DataSource;
        }
        private static void AddCourse(
        string code,
        string name,
        string department,
        string term,
        int year,
        string instructor,
        string day,
        string time,
        string room,
        int capacity,
        int enrolledCount)
        {
            DataRow r = CourseData.Courses.NewRow();

            r["Code"] = code;
            r["Name"] = name;
            r["Department"] = department;
            r["Term"] = term;
            r["Year"] = year;
            r["Instructor"] = instructor;
            r["Day"] = day;
            r["Time"] = time;
            r["Room"] = room;
            r["Capacity"] = capacity;
            r["EnrolledCount"] = enrolledCount;

            CourseData.Courses.Rows.Add(r);
        }

        private static void Enroll(string studentId, string code, string status)
        {
            DataRow r = CourseData.Enrollments.NewRow();
            r["StudentId"] = studentId;
            r["CourseCode"] = code;
            r["Status"] = status;
            r["JoinedAt"] = DateTime.Now;
            CourseData.Enrollments.Rows.Add(r);
        }
        [TestMethod]
        public void ReportSummary_Percentage()
        {
            Console.WriteLine("@TestMethod: ReportSummary_Percentage");
            AddCourse("CS101", "Intro to Programming", "CS",
                      "Fall", 2026, "Dr. Lee", "Mon",
                      "09:00-10:30", "A101", 4, 2);
            Enroll("1000000", "CS101", "Registered");
            Enroll("1000001", "CS101", "Registered");

            Assert.AreEqual(50, (int)Open()[0]["% Full"]);
        }
        [TestMethod]
        public void ReportSummary_FilterTerm()
        {
            Console.WriteLine("@TestMethod: ReportSummary_FilterTerm");
            AddCourse("MATH201", "Linear Algebra", "MATH",
                      "Fall", 2026, "Dr. Garcia", "Thu",
                      "09:00-10:30", "C302", 35, 0);
            AddCourse("FIN201", "Corporate Finance", "FIN",
                      "Winter", 2026, "Dr. Patel", "Tue",
                      "09:00-10:30", "A103", 25, 0);
            Assert.AreEqual(2, Open().Count);                 // actual count should be two

            ComboBox cmb = (ComboBox)form.Controls.Find("cmbTerm", true)[0];
            cmb.SelectedItem = "Fall";

            DataGridView grid = (DataGridView)form.Controls.Find("dgvReport", true)[0];
            DataView rows = (DataView)grid.DataSource;       
            Assert.AreEqual(1, rows.Count);
            Assert.AreEqual("MATH201", rows[0]["Code"].ToString());
        }
    }
}
