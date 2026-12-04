using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sign_In_GUI
{
    public partial class Admin_View : Form
    {
        public Admin_View()
        {
            InitializeComponent();
        }
        private void Admin_View_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvStudents.DataSource = StudentData.GetAllStudents();
        }

        private void ClearFields()
        {
            txtStudentId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            dgvStudents.ClearSelection();
        }

        // CREATE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            bool ok = StudentData.RegisterStudent(
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPassword.Text);

            if (!ok)
            {
                MessageBox.Show("A student with that email already exists.");
                return;
            }

            MessageBox.Show("Student added. ID: " + StudentData.LastAssignedId);
            RefreshGrid();
            ClearFields();
        }

        // Fill the textboxes when a row is clicked
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            txtStudentId.Text = Convert.ToString(row.Cells["StudentID"].Value);
            txtFirstName.Text = Convert.ToString(row.Cells["FirstName"].Value);
            txtLastName.Text = Convert.ToString(row.Cells["LastName"].Value);
            txtEmail.Text = Convert.ToString(row.Cells["Email"].Value);
            txtPassword.Text = Convert.ToString(row.Cells["Password"].Value);
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("Select a student from the list first.");
                return;
            }

            bool ok = StudentData.UpdateStudent(
                txtStudentId.Text,
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPassword.Text);

            if (!ok)
            {
                MessageBox.Show("Update failed (student not found or email already used).");
                return;
            }

            RefreshGrid();
            ClearFields();
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("Select a student from the list first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete student " + txtStudentId.Text + "?",
                "Confirm", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                StudentData.DeleteStudent(txtStudentId.Text);
                RefreshGrid();
                ClearFields();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void Admin_View_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // Form1 was only hidden, so close the whole app
        }

        private void btnDeptHead_Click(object sender, EventArgs e)
        {
            new DepartmentHead_View().ShowDialog();
        }

    }
}
