using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace Sign_In_GUI
{
    public partial class DropCourse_Form : Form
    {
        public DropCourse_Form()
        {
            InitializeComponent();
            LoadMyCourses();  
            //display user's name once they open the panel
            if (Session.Studentname != null)
            {
                lblUsername.Text = "Hello, " + Session.FullName;
            }
        }

        private void DropCourse_Form_Load(object sender, EventArgs e)
        {
            LoadMyCourses();
        }

        private void LoadMyCourses()
        {
            string id = Session.Studentname;

            DataTable t = new DataTable();
            t.Columns.Add("Code");
            t.Columns.Add("Name");
            t.Columns.Add("Term");
            t.Columns.Add("Status");

            foreach (DataRow en in CourseData.Enrollments.Select(
                "StudentId = '" + id.Replace("'", "''") + "'"))
            {
                string code = en["CourseCode"].ToString();
                DataRow[] c = CourseData.Courses.Select("Code = '" + code + "'");

                string name = c.Length > 0 ? c[0]["Name"].ToString() : "";
                string term = c.Length > 0 ? c[0]["Term"] + " " + c[0]["Year"] : "";

                string status = en["Status"].ToString();
                if (status == "Waitlisted")
                    status += " (#" + CourseData.GetWaitlistPosition(id, code) + ")";

                t.Rows.Add(code, name, term, status);
            }

            dgvMyCourses.DataSource = t;
        }

        private void btnDrop_Click(object sender, EventArgs e)
        {
            //to warn user and force them to select an item
            if (dgvMyCourses.Rows.Count == 0)
            {
                MessageBox.Show("You have no courses to drop.");
                return;
            }

            if (dgvMyCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a course to drop.");
                return;
            }

            string code = dgvMyCourses.SelectedRows[0].Cells["Code"].Value.ToString();

            if (MessageBox.Show("Drop " + code + "?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string promoted = CourseData.DropCourse(Session.Studentname, code);
            CourseData.AddNotification(Session.Studentname, "You dropped " + code + ".");
            if (promoted != null)
                CourseData.AddNotification(promoted, "A seat opened in " + code + " and you are now registered.");

            MessageBox.Show(promoted == null
                ? "You have dropped " + code + "."
                : "You have dropped " + code + ". Your seat went to the next student on the waitlist.");

            LoadMyCourses();   // refresh the list
            dgvMyCourses.ClearSelection();
        }
    }
}
