using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace Sign_In_GUI
{
    public partial class CourseSearch_Form : Form
    {
        DataView view;

        public CourseSearch_Form()
        {
            InitializeComponent();
            //fit screen size automatically
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            //display user's name once they open the panel
            if (Session.Studentname != null)
            {
                lblUsername.Text = "Hello, " + Session.FullName;
            }
        }       

        private void CourseSearch_Form_Load(object sender, EventArgs e)
        {
            // Term dropdown
            cmbTerm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTerm.Items.Add("All");
            cmbTerm.Items.Add("Fall");
            cmbTerm.Items.Add("Winter");
            cmbTerm.Items.Add("Summer");
            cmbTerm.SelectedIndex = 0;

            // Show ALL courses when the form opens
            view = new DataView(CourseData.Courses);
            dataGridView1.DataSource = view;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
        private void FilterTerm()
        {
            string code = txtCode.Text.Trim().Replace("'", "''");
            string term = cmbTerm.Text;

            string filter = "1=1";
            if (code != "")
                filter += " AND Code LIKE '%" + code + "%'";
            if (term != "All" && term != "")
                filter += " AND Term = '" + term + "'";

            view.RowFilter = filter;

            if (view.Count == 0)
                MessageBox.Show("No courses found.");

        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            FilterTerm();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode.Text = "";
            cmbTerm.SelectedIndex = 0;
            view.RowFilter = "";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a course first.");
                return;
            }

            DataRow course = ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).Row;
            string code = course["Code"].ToString();
            string studentId = Session.Studentname;

            // Already enrolled?
            DataRow[] existing = CourseData.Enrollments.Select(
                "StudentId = '" + studentId.Replace("'", "''") + "' AND CourseCode = '" + code + "'");
            if (existing.Length > 0)
            {
                MessageBox.Show("You are already " + existing[0]["Status"] + " in " + code + ".");
                return;
            }

            // Prerequisite check
            var missing = CourseData.GetMissingPrerequisites(studentId, code);
            if (missing.Count > 0)
            {
                MessageBox.Show(
                    "You cannot register for " + code + ".\nMissing prerequisites: " + string.Join(", ", missing),
                    "Prerequisite Check");
                return;
            }

            int capacity = (int)course["Capacity"];
            int enrolled = (int)course["EnrolledCount"];
            string status;

            if (enrolled < capacity)
            {
                status = "Registered";
                course["EnrolledCount"] = enrolled + 1;
            }
            else
            {
                status = "Waitlisted";
            }

            CourseData.Enrollments.Rows.Add(studentId, code, status, DateTime.Now);
            CourseData.SaveCourses();
            CourseData.SaveEnrollments();

            CourseData.AddNotification(studentId, status == "Registered"
            ? "You are registered for " + code + " (" + course["Name"] + ")."
            : "You were added to the waitlist for " + code + ", position #" + CourseData.GetWaitlistPosition(studentId, code) + ".");

            MessageBox.Show(status == "Registered"
                ? "Registered for " + code + "."
                : code + " is full. You have been added to the waitlist.");
        }

        private void cmbTerm_SelectedIndexChanged(object sender, EventArgs e)
        {
            //int Selected = cmbTerm.SelectedIndex; //all=0, 
            if (view != null) FilterTerm();


        }

        private void btnMyCourses_Click(object sender, EventArgs e)
        {
            using (MyCourses_Form f = new MyCourses_Form())
            {
                f.ShowDialog(this);
            }
        }


    }
}