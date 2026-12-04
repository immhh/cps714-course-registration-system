using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Sign_In_GUI
{
    public static class CourseData
    {
        //public static DataTable Notifications = new DataTable("Notifications");
        //static string notifPath = Path.Combine(Application.StartupPath, "notifications.xml");

        //public static DataTable Courses = new DataTable("Courses");
        //public static DataTable Enrollments = new DataTable("Enrollments");
        //public static DataTable Completed = new DataTable("Completed");
        //static string completedPath = Path.Combine(Application.StartupPath, "completed.xml");
        //static string coursePath = Path.Combine(Application.StartupPath, "courses.xml");
        //static string enrollPath = Path.Combine(Application.StartupPath, "enrollments.xml");
        // XML data directory
        public static string DataDirectory = Application.StartupPath;

        // DataTables
        public static DataTable Notifications = new DataTable("Notifications");
        public static DataTable Courses = new DataTable("Courses");
        public static DataTable Enrollments = new DataTable("Enrollments");
        public static DataTable Completed = new DataTable("Completed");

        // XML file paths
        static string notifPath
        {
            get
            {
                return Path.Combine(DataDirectory, "notifications.xml");
            }
        }

        static string completedPath
        {
            get
            {
                return Path.Combine(DataDirectory, "completed.xml");
            }
        }

        static string coursePath
        {
            get
            {
                return Path.Combine(DataDirectory, "courses.xml");
            }
        }

        static string enrollPath
        {
            get
            {
                return Path.Combine(DataDirectory, "enrollments.xml");
            }
        }

        public static void Load()
        {
            // Courses
            if (File.Exists(coursePath))
            {
                Courses.ReadXml(coursePath);
            }
            else
            {
                Courses.Columns.Add("Code");
                Courses.Columns.Add("Name");
                Courses.Columns.Add("Department");
                Courses.Columns.Add("Term");
                Courses.Columns.Add("Year", typeof(int));
                Courses.Columns.Add("Instructor");
                Courses.Columns.Add("Day");
                Courses.Columns.Add("Time");
                Courses.Columns.Add("Room");
                Courses.Columns.Add("Capacity", typeof(int));
                Courses.Columns.Add("EnrolledCount", typeof(int));

                Courses.Rows.Add("CS101", "Intro to Programming", "CS", "Fall", 2026, "Dr. Lee", "Mon", "09:00-10:30", "A101", 30, 0);
                Courses.Rows.Add("CS201", "Data Structures", "CS", "Fall", 2026, "Dr. Chen", "Wed", "13:00-14:30", "B204", 25, 0);
                Courses.Rows.Add("CS202", "Computer Organization", "CS", "Fall", 2026, "Dr. Patel", "Tue", "09:00-10:30", "A103", 25, 0);
                Courses.Rows.Add("MATH201", "Linear Algebra", "MATH", "Fall", 2026, "Dr. Garcia", "Thu", "09:00-10:30", "C302", 35, 0);
                Courses.Rows.Add("MATH210", "Discrete Mathematics", "MATH", "Fall", 2026, "Dr. Garcia", "Mon", "14:00-15:30", "C302", 35, 0);

                // FIN
                Courses.Rows.Add("FIN201", "Corporate Finance", "FIN", "Winter", 2027, "Dr. Wong", "Wed", "14:00-15:30", "E201", 40, 0);
                Courses.Rows.Add("FIN310", "Financial Markets", "FIN", "Winter", 2027, "Dr. Rossi", "Fri", "09:00-10:30", "E203", 30, 0);
                Courses.Rows.Add("FIN101", "Principles of Finance", "FIN", "Fall", 2026, "Dr. Wong", "Mon", "11:00-12:30", "E201", 45, 0);
                Courses.Rows.Add("FIN210", "Financial Accounting", "FIN", "Fall", 2026, "Dr. Taylor", "Tue", "13:00-14:30", "E202", 40, 0);
                Courses.Rows.Add("FIN301", "Investments", "FIN", "Summer", 2026, "Dr. Taylor", "Thu", "10:00-11:30", "E202", 35, 0);

                // ENG (capacity 1, handy for testing the waitlist)
                Courses.Rows.Add("ENG101", "Academic Writing", "ENG", "Summer", 2026, "Dr. Brown", "Thu", "14:00-15:30", "D102", 1, 0);

                // Liberal Studies
                Courses.Rows.Add("LBST101", "Critical Thinking", "LBST", "Fall", 2026, "Dr. Adams", "Fri", "10:00-11:30", "D201", 50, 0);
                Courses.Rows.Add("LBST130", "Intro to Psychology", "LBST", "Fall", 2026, "Dr. Evans", "Wed", "15:00-16:30", "D202", 45, 0);
                Courses.Rows.Add("LBST120", "World History", "LBST", "Summer", 2026, "Dr. Moore", "Mon", "10:00-11:30", "D103", 50, 0);
                Courses.Rows.Add("LBST150", "Environmental Studies", "LBST", "Summer", 2026, "Dr. Evans", "Fri", "13:00-14:30", "D202", 40, 0);
                SaveCourses();
            }
            if (!Courses.Columns.Contains("Prerequisites"))
            {
                Courses.Columns.Add("Prerequisites", typeof(string));

                SetPrereq("CS201",   "CS101");
                SetPrereq("CS202",   "CS101");
                SetPrereq("MATH210", "MATH201");
                SetPrereq("FIN201",  "FIN101");
                SetPrereq("FIN301",  "FIN101");
                SetPrereq("FIN310",  "FIN201");

                SaveCourses();   // rewrites courses.xml with the new column in the schema
            }

            // Enrollments
            if (File.Exists(enrollPath))
            {
                Enrollments.ReadXml(enrollPath);
                if (!Enrollments.Columns.Contains("JoinedAt"))
                    Enrollments.Columns.Add("JoinedAt", typeof(DateTime));
            }
            else
            {
                Enrollments.Columns.Add("StudentId");
                Enrollments.Columns.Add("CourseCode");
                Enrollments.Columns.Add("Status");   // Registered / Waitlisted
                Enrollments.Columns.Add("JoinedAt", typeof(DateTime));
                SaveEnrollments();
            }
            if (File.Exists(completedPath))
            {
                Completed.ReadXml(completedPath);
            }
            else
            {
                Completed.Columns.Add("StudentId");
                Completed.Columns.Add("CourseCode");

                // test data: Alice has finished two courses, Alex has none
                Completed.Rows.Add("1000000", "CS101");
                Completed.Rows.Add("1000000", "MATH201");
                SaveCompleted();
            }
            if (File.Exists(notifPath))
            {
                Notifications.ReadXml(notifPath);
            }
            else
            {
                Notifications.Columns.Add("StudentId");
                Notifications.Columns.Add("Message");
                Notifications.Columns.Add("CreatedAt", typeof(DateTime));
                Notifications.Columns.Add("IsRead", typeof(bool));
                SaveNotifications();
            }
        }
        // 1 = first in line, 0 = not on the waitlist
        public static int GetWaitlistPosition(string studentId, string code)
        {
            DataRow[] waiting = Enrollments.Select(
                "CourseCode = '" + code + "' AND Status = 'Waitlisted'", "JoinedAt ASC");

            for (int i = 0; i < waiting.Length; i++)
                if (waiting[i]["StudentId"].ToString() == studentId)
                    return i + 1;
            return 0;
        }

        // Drops a student. Returns the ID of the waitlisted student who got the seat, or null.
        public static string DropCourse(string studentId, string code)
        {
            DataRow[] mine = Enrollments.Select(
                "StudentId = '" + studentId.Replace("'", "''") + "' AND CourseCode = '" + code + "'");
            if (mine.Length == 0) return null;

            bool wasRegistered = mine[0]["Status"].ToString() == "Registered";
            mine[0].Delete();
            Enrollments.AcceptChanges();

            string promoted = null;

            if (wasRegistered)
            {
                DataRow course = Courses.Select("Code = '" + code + "'")[0];

                DataRow[] next = Enrollments.Select(
                    "CourseCode = '" + code + "' AND Status = 'Waitlisted'", "JoinedAt ASC");

                if (next.Length > 0)
                {
                    next[0]["Status"] = "Registered";           // seat goes to first in line
                    promoted = next[0]["StudentId"].ToString(); // EnrolledCount stays the same
                }
                else
                {
                    course["EnrolledCount"] = (int)course["EnrolledCount"] - 1; // seat is free
                }
            }

            SaveCourses();
            SaveEnrollments();
            return promoted;
        }
        //department head functionality
        static bool StudentExists(string studentId)
        {
            string path = Path.Combine(Application.StartupPath, "students.xml");
            if (!File.Exists(path)) return false;

            XDocument doc = XDocument.Load(path);
            return doc.Descendants("Student")
                      .Any(s => (string)s.Element("StudentID") == studentId);
        }

        public static bool OverrideRegister(string studentId, string code, string reason, out string message)
        {
            studentId = studentId.Trim();
            code = code.Trim().ToUpper();

            if (!StudentExists(studentId))
            {
                message = "Student ID " + studentId + " was not found.";
                return false;
            }

            DataRow[] c = Courses.Select("Code = '" + code.Replace("'", "''") + "'");
            if (c.Length == 0)
            {
                message = "Course " + code + " was not found.";
                return false;
            }
            DataRow course = c[0];

            DataRow[] existing = Enrollments.Select(
                "StudentId = '" + studentId.Replace("'", "''") + "' AND CourseCode = '" + code.Replace("'", "''") + "'");

            if (existing.Length > 0 && existing[0]["Status"].ToString() == "Registered")
            {
                message = "This student is already registered in " + code + ".";
                return false;
            }

            // remember what is being bypassed, for the confirmation message
            string bypassed = string.Join(", ", GetMissingPrerequisites(studentId, code));
            bool wasFull = (int)course["EnrolledCount"] >= (int)course["Capacity"];

            if (existing.Length > 0)
                existing[0]["Status"] = "Registered";                    // was waitlisted
            else
                Enrollments.Rows.Add(studentId, code, "Registered", DateTime.Now);

            course["EnrolledCount"] = (int)course["EnrolledCount"] + 1;

            SaveCourses();
            SaveEnrollments();

            AddNotification(studentId,
                "The department approved an exception: you are now registered for " + code + "."
                + (reason.Trim() != "" ? " Reason: " + reason.Trim() : ""));

            message = "Override complete for " + code + ".";
            if (bypassed != "") message += "\nPrerequisites bypassed: " + bypassed;
            if (wasFull) message += "\nThe class was full, so it is now over capacity.";
            return true;
        }
        //
        public static void SaveCourses()
        {
            Courses.WriteXml(coursePath, XmlWriteMode.WriteSchema);
        }
        static void SetPrereq(string code, string prereqs)
        {
            DataRow[] r = Courses.Select("Code = '" + code + "'");
            if (r.Length > 0) r[0]["Prerequisites"] = prereqs;
        }
        public static void AddNotification(string studentId, string message)
        {
            Notifications.Rows.Add(studentId, message, DateTime.Now, false);
            SaveNotifications();
        }

        public static void SaveNotifications()
        {
            Notifications.WriteXml(notifPath, XmlWriteMode.WriteSchema);
        }

        // Returns the prerequisites the student has NOT completed. Empty list = eligible.
        public static List<string> GetMissingPrerequisites(string studentId, string code)
        {
            var missing = new List<string>();

            DataRow[] course = Courses.Select("Code = '" + code.Replace("'", "''") + "'");
            if (course.Length == 0) return missing;

            string text = course[0]["Prerequisites"] == DBNull.Value
                ? "" : course[0]["Prerequisites"].ToString();

            foreach (string p in text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string req = p.Trim();
                DataRow[] done = Completed.Select(
                    "StudentId = '" + studentId.Replace("'", "''") + "' AND CourseCode = '" + req.Replace("'", "''") + "'");
                if (done.Length == 0) missing.Add(req);
            }
            return missing;
        }

        public static void MarkCompleted(string studentId, string code)
        {
            DataRow[] exists = Completed.Select(
                "StudentId = '" + studentId.Replace("'", "''") + "' AND CourseCode = '" + code + "'");
            if (exists.Length == 0)
            {
                Completed.Rows.Add(studentId, code);
                SaveCompleted();
            }
        }

        public static void SaveCompleted()
        {
            Completed.WriteXml(completedPath, XmlWriteMode.WriteSchema);
        }

        public static void SaveEnrollments()
        {
            Enrollments.WriteXml(enrollPath, XmlWriteMode.WriteSchema);
        }
    }

    public static class Session
    {
        public static string Studentname;   // set this after a successful login
        public static string Role;
        public static string FullName;
    }
}