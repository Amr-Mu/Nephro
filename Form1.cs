using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer;

namespace Nephro_WinForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

      
        

        private void Form1_Load(object sender, EventArgs e)
        {
           

            
        }

        private void guna2Button13_Click(object sender, EventArgs e)
        {
            ShowAllPatients Allpatients = new ShowAllPatients();
            this.Visible = false;
            Allpatients.ShowDialog();
            this.Visible = true;
        }

        private void btnAddNewPatient_Click(object sender, EventArgs e)
        {
            AddUpdatePatient frmAddNew = new AddUpdatePatient(-1);
            this.Visible = false;
            frmAddNew.ShowDialog();
            this.Visible = true;

        }

        private void btnUpdatePatient_Click(object sender, EventArgs e)
        {
            Find frmFind = new Find(0);
            this.Visible = false;
            frmFind.ShowDialog();
            this.Visible = true;
        }

        private void btnDeletePatient_Click(object sender, EventArgs e)
        {
            Find frmFind = new Find(1);
            this.Visible = false;
            frmFind.ShowDialog();
            this.Visible = true;
        }

        private void Show_Hide_Panels(Panel pl)
        {

            pl.Visible = !pl.Visible;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            PnlPatientsDecisions.Visible = false;
            pnlDecisionsSettings.Visible = false;
            Show_Hide_Panels(PnlPatients);
        }


        private void guna2Button11_Click(object sender, EventArgs e)
        {
            PnlPatients.Visible = false;
            pnlDecisionsSettings.Visible = false;
            Show_Hide_Panels(PnlPatientsDecisions);
        }

        private void guna2Button12_Click(object sender, EventArgs e)
        {
            PnlPatients.Visible = false;
            PnlPatientsDecisions.Visible = false;
            Show_Hide_Panels(pnlDecisionsSettings);
        }

        private void pbExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblAddPD_Click(object sender, EventArgs e)
        {
           AddUpdatePD frmAddPD = new AddUpdatePD(-1);
            this.Visible = false;
            frmAddPD.ShowDialog();
            this.Visible = true;
        }

        private void lblUpdatePD_Click(object sender, EventArgs e)
        {
            FindPD frmFindPD = new FindPD(0);
            Point p = new Point(400,150);
            frmFindPD.Location = p;
            this.Visible = false;
            frmFindPD.ShowDialog();
            this.Visible = true;
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            FindPD frmFindPD = new FindPD(1);
            this.Visible = false;
            frmFindPD.ShowDialog();
            this.Visible = true;
        }

        private void btnFindPD_Click(object sender, EventArgs e)
        {
            ViewPD frmViewPD = new ViewPD(4);
            this.Visible = false;
            frmViewPD.ShowDialog();
            this.Visible = true;
        }

        private void btnPDstatus_Click(object sender, EventArgs e)
        {
            ViewPD frmViewPD = new ViewPD(0);
            this.Visible = false;
            frmViewPD.ShowDialog();
            this.Visible = true;
        }

        private void btnPDLeftDays_Click(object sender, EventArgs e)
        {
            ViewPD frmViewPD = new ViewPD(1);
            this.Visible = false;
            frmViewPD.ShowDialog();
            this.Visible = true;
        }

        private void btnPDendingthismonth_Click(object sender, EventArgs e)
        {
            ViewPD frmViewPD = new ViewPD(2);
            this.Visible = false;
            frmViewPD.ShowDialog();
            this.Visible = true;
        }

        private void btnEndingEnsurance_Click(object sender, EventArgs e)
        {
            ViewPD frmViewPD = new ViewPD(3);
            this.Visible = false;
            frmViewPD.ShowDialog();
            this.Visible = true;
        }

        private void AddNewTybe_Click(object sender, EventArgs e)
        {
            AddUpdateDecisionTybe frmAddDecisionTybe = new AddUpdateDecisionTybe(-1);
            this.Visible = false;
            frmAddDecisionTybe.ShowDialog();
            this.Visible = true;
        }

        private void guna2Button9_Click(object sender, EventArgs e)
        {
            AddUpdateDecisionTybe frmAddDecisionTybe = new AddUpdateDecisionTybe(0);
            this.Visible = false;
            frmAddDecisionTybe.ShowDialog();
            this.Visible = true;
        }

        private void guna2Panel3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized; // عمل minimize  عند الضط على البانال السفلى
        }

        private void btnExpCards_Click(object sender, EventArgs e)
        {
            ExpiredCards frmEpiredCards = new ExpiredCards();
            this.Visible = false;
            frmEpiredCards.ShowDialog();
            this.Visible = true;
        }
    }
}
