using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Monitoring
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }
        void LoadChildForm( Form childForm)
        {
            mainpanel.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.WindowState = FormWindowState.Normal;   // new
            childForm.MinimumSize = Size.Empty;
            childForm.AutoSize = false;
            childForm.AutoScroll = false;

            childForm.Dock = DockStyle.Fill;
            mainpanel.Controls.Add(childForm);
            childForm.Show();
        }
        private void foreverButton1_Click(object sender, EventArgs e)
        {
            LoadChildForm(new FormDashboard());
        }

        private void foreverButton2_Click(object sender, EventArgs e)
        {
        }

        private void datalogs_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void menu_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void menu_Click(object sender, EventArgs e)
        {

        }

        private void enterBatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void mainpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Main_Load(object sender, EventArgs e)
        {
            LoadChildForm(new FormDashboard());
            profile.Text = "Hello, " + Session.Username;
        }

        private void panel1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
           
            Smart_Monitoring.Session.Logout();
            
        }

        private void menu_MouseEnter_1(object sender, EventArgs e)
        {

        }

        private void panel2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_MouseEnter(object sender, EventArgs e)
        {
           logout.Show(log.PointToScreen(new Point(0, log.Height)));
        }

        private void labelEdit1_MouseEnter(object sender, EventArgs e)
        {
            logout.Show(log.PointToScreen(new Point(0, profile.Height)));
        }

        private void parrotPictureBox1_MouseEnter(object sender, EventArgs e)
        {
            logout.Show(log.PointToScreen(new Point(0, pic.Height)));
        }

        private void caretaker_Click(object sender, EventArgs e)
        {

        }

        private void caretaker_MouseEnter(object sender, EventArgs e)
        {
            logout.Show(log.PointToScreen(new Point(0, caretaker.Height)));
        }

        private void profile_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
          
            LoadChildForm(new FormRooms(Session.UserId));
        }

        private void logout_Opening(object sender, CancelEventArgs e)
        {

        }

        private void settigs_Click(object sender, EventArgs e)
        {
            LoadChildForm(new FormSetup(Session.UserId));
        }

        private void foreverButton1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void foreverButton2_Click_1(object sender, EventArgs e)
        {
            LoadChildForm(new FormReports(Session.UserId));
        }
    }
}
