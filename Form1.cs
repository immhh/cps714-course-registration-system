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
    public partial class Form1 : Form
    {
        //private static readonly Random rng = new Random(); //for randomly generate id num
        string txtPassword;
        public Form1()
        {
            InitializeComponent();
            Text = "University Course And Study Registration System";
            Topic.Text = "Welcome Back!";
            Size = new Size(686, 563); //This resize your window 
            //Size = new Size(1552, 840);
            RoleSelect.SelectedIndex = -1;
            txtWarning.Text = "";
            pwWarning.Text = "";
        }
        public class StudentRecord
        {
            public int SId;
            public string FName;
            public string LName;
            public string EmailAddr;
            public string SPassword;
        }
        //create a list to store record
        List<StudentRecord> studentList = new List<StudentRecord>();

        private void cmdOK_Click(object sender, EventArgs e)
        {
            string wth = Width.ToString();
            string hgt = Height.ToString();
            OutMsg.Text = "";
            txtWarning.Text = "";
            pwWarning.Text = "";
            //OutMsg.Text = "(" + wth + "," + hgt + ")\r\n";
            if (RoleSelect.SelectedIndex == -1)
            {
                OutMsg.Text = "Please select your role.";
                return;
            }           
            string selected = RoleSelect.Text;
            CheckIsStudent();
            //OutMsg.Text += "The selected role is " + selected;
            string IDNum = ID_entry.Text.Trim();
            bool idOK = true;
            string pw = student_pw.Text;
            //string pass = txtPassword.Text;

            // Admin login
            if (IDNum == "admin" && pw == "admin123")
            {
                Admin_View adminForm = new Admin_View();
                adminForm.Show();
                this.Hide();
                return;
            }
            //Only an ID and password that match a record can login
            if (StudentData.ValidateLoginById(ID_entry.Text.Trim(), student_pw.Text))
            {
                // find this student's record
                DataRow student = null;
                foreach (DataRow r in StudentData.GetAllStudents().Rows)
                {
                    if (Convert.ToString(r["StudentID"]) == ID_entry.Text.Trim())
                    {
                        student = r;
                        break;
                    }
                }

                if (student != null)
                {
                    Session.Studentname = ID_entry.Text.Trim();
                    Session.FullName = student["FirstName"] + " " + student["LastName"];

                    OutMsg.Text = "Login successful!\r\nWelcome, " + Session.FullName + ".";
                }
            }
            else
            {
                OutMsg.Text = "Invalid ID or password. If you are new, please sign up first.";
            }
                       
            if (RoleSelect.SelectedIndex == 0)       
            {
                if (IDNum.Length < 7 || !IDNum.All(char.IsDigit))
                {
                    txtWarning.Text = "Please enter 7 digits.";
                    idOK = false;
                }
                else
                {
                    Session.Studentname = IDNum;     // the 7-digit ID the student typed
                    Session.Role = "Student";
                    //OutMsg.Text += "The selected role is " + selected;
                    Student_View StudentView_dlg = new Student_View();
                    StudentView_dlg.ShowDialog();
                }

            }
            else if (RoleSelect.SelectedIndex == 1)   
            {
                //if (IDNum.Length < 3 || !IDNum.All(char.IsLetterOrDigit))
                if ((IDNum.Length < 3 || !IDNum.All(char.IsLetterOrDigit)) && false) //debug purpose only
                {
                    txtWarning.Text = "ERROR.";
                    OutMsg.Text = "Username must be at least 3 characters, letters and digits only.";
                    OutMsg.ForeColor = Color.Red;
                    idOK = false;
                }
                else
                {
                    Instructor_View InstrView_dlg = new Instructor_View();
                    InstrView_dlg.ShowDialog();
                    if (InstrView_dlg.DataConfirmed)
                    {
                        OutMsg.Text = "User has confirmed the data";





                    }
                    else
                    {
                        OutMsg.Text = "User has quitted the data entry";

                    }


                }
            }
            else if (RoleSelect.SelectedIndex == 2)     // Administrator validation
            {
                if (IDNum.Length < 3)
                {
                    txtWarning.Text = "ID must be at least 3 characters";
                    idOK = false;
                }
            }          
            //if(IsStudent) OutMsg.Text += "\r\nStudent ID entered = " + Student_ID.Text;
            ID_entry.Visible = true;
            Valid_pw();
            //-------Check the registered students ( So far Student role only)           
            int inputId;
            if (RoleSelect.SelectedIndex == 0 && idOK && int.TryParse(IDNum, out inputId) && student_pw.Text.Length >= 8)
            {
                StudentRecord student = studentList.FirstOrDefault(s =>
                    s.SId == inputId && s.SPassword == student_pw.Text);

                //if (student != null)
                //    OutMsg.Text = "Login successful!\r\nWelcome, " + student.FName + " " + student.LName + ".";
                //else
                //    OutMsg.Text = "Login failed: incorrect student ID or password.";
            }
            

        }

        private void RoleSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            OutMsg.Text = "";
            txtWarning.Text = "";
            CheckIsStudent();
            pwWarning.Text = "";
            ID_entry.Text = "";
            if (RoleSelect.SelectedItem == null)
            {
                lbl_IDfield.Visible = false;
                ID_entry.Visible = false;

                lblS_pw.Visible = false;
                student_pw.Visible = false;

                lblDepartment.Visible = false;
                txtDepartment.Visible = false;

                return;
            }

            string role = RoleSelect.SelectedItem.ToString();
            lblS_pw.Visible = true;
            lblDepartment.Visible = false;
            txtDepartment.Visible = false;
            ID_entry.Visible = true;
            lbl_IDfield.Visible = true;
            student_pw.Visible = true;
            if (role == "Student")
            {
                lbl_IDfield.Text = "Student ID:";

            }
            else if (role == "Instructor")
            {
                lbl_IDfield.Text = "Username:";
                lblDepartment.Visible = true;
                txtDepartment.Visible = true;
            }
            else if (role == "Administrator")
            {
                lbl_IDfield.Text = "Admin ID:";
                lblS_pw.Text = "Password:";
            }
        }

        void CheckIsStudent()
        {
            bool IsStudent = RoleSelect.SelectedIndex == 0; //If the user chose the first item, it must be a student
            //lblStudentID.Visible = IsStudent;
            ID_entry.Visible = IsStudent;
            
        }
        void Valid_pw()
        {
            string studentPW = student_pw.Text;
            bool isValid = !string.IsNullOrEmpty(studentPW) && studentPW.Length>=8;
            if (isValid==false) pwWarning.Text += "Please enter valid password.";

        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            Password_Reset Pwd_Rst_dlg = new Password_Reset(); //Creating a new dialog
            Pwd_Rst_dlg.ShowDialog(); //This launches the new dialog
            if (Pwd_Rst_dlg.bConfirmed) //Now the dialog is closed and password has been confirmed, checking...
            {
                txtPassword = Pwd_Rst_dlg.strNewPassword;
                OutMsg.Text = "You have change your password successfully!\r\n";
                OutMsg.Text = "New password is " + txtPassword;
            }
            else
            {
                OutMsg.Text = "Password unchanged";
            }
        }
        private void label1_Click_Click(object sender, EventArgs e)
        {
            signup signupDlg = new signup();
            OutMsg.Text = "";
            signupDlg.ShowDialog();
            if (!signupDlg.DataValid) return;
            string userFirstName = signupDlg.userFirstName;
            string userLastName = signupDlg.userLastName;
            string userEmail = signupDlg.userEmail;
            string userPassword = signupDlg.userPassword;
            bool alreadyRegistered = studentList.Any(s =>
                string.Equals(s.EmailAddr, userEmail, StringComparison.OrdinalIgnoreCase));

            if (alreadyRegistered)
            {
                OutMsg.Text = "You have already registered!\r\n" +
                              "Please return to Login page.";
                return;
            }
            //OutMsg.Text = "The following data obtained:\r\n";
            //----------select "Student" so the ID/password boxes show
            RoleSelect.SelectedIndex = 0;        
            //ID_entry.Text = userId.ToString();   
            student_pw.Clear();
            ID_entry.Focus();
            //----------
            OutMsg.Text = "Sign up successful!\r\n";
            //OutMsg.Text += "  Hello! Your assigned student ID is: " + userId + "\r\n";
            OutMsg.Text += "  First name = " + userFirstName+"\r\n";
            OutMsg.Text += "  Last name = " + userLastName + "\r\n";
            OutMsg.Text += "  Email = " + userEmail;
            OutMsg.Text += "Please keep your info secure, you need it to log in.";
            studentList.Add(new StudentRecord
            {
                //SId = userId,
                FName=userFirstName,
                LName=userLastName,
                EmailAddr=userEmail,
                SPassword=userPassword,
            });
            
        }
        
        

    }
}
