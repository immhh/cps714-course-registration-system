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
    public partial class DepartmentHead_View : Form
    {
        public DepartmentHead_View()
        {
            InitializeComponent();
        }

        private void btnOverride_Click(object sender, EventArgs e)
        {
            Override_Form Override_Dlg = new Override_Form();
            Override_Dlg.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Report_Form Report_Dlg = new Report_Form();
            Report_Dlg.ShowDialog();
        }
    }
}
