using BusinessLayer;
using Guna.UI2.WinForms;
using System;
using System.Data;
using System.Windows.Forms;

namespace Nephro_WinForm
{

    public partial class ViewPD : Form
    {
        private DataTable dt = new DataTable();


        public enum enMode {PDstatus=0,PDleftdays=1,EndingThisMonth=2,EndingEnsurance=3 ,FindPatientDecision=4 };

        private enMode _Mode;


        public ViewPD(int mode)
        {
            InitializeComponent();
            _Mode = (enMode)mode;
        }

        private void ViewPD_Load(object sender, EventArgs e)
        {
            DGVpd.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize; //  عشان صف الاسامى بتاع الاعمده اللى فى الاول يظهر

            _LoadData();


        }

        private void _LoadData()
        {
           

            switch (_Mode)
            {
                case enMode.PDstatus:
                    {
                        btnSearch.Visible = true;
                        txtSearch.Visible = true;
                        dt = clsPatientsDecisions.GetPatientsDecisionsStatus();
                        DGVpd.DataSource = dt;
                    }
                    break;
                
                case enMode.PDleftdays:
                    {
                        btnSearch.Visible = true;
                        txtSearch.Visible = true;
                        dt = clsPatientsDecisions.GetPatientsDecisionsLeftDays();
                        DGVpd.DataSource = dt;
                    }
                    break;
                
                case enMode.EndingThisMonth:
                    {
                        dt = clsPatientsDecisions.GetEndingDecisionThisMonth();
                        DGVpd.DataSource = dt;
                    }
                    break;
                case enMode.EndingEnsurance:
                    {
                        dt = clsPatientsDecisions.GetEndingDecisionEnsurance();
                        DGVpd.DataSource = dt;
                    } 
                    break;
                    case enMode.FindPatientDecision:
                    {
                        btnSearch.Visible = true;
                        txtSearch.Visible = true;

                    }
                    break;
                default:
                    {

                    }
                    break;
            }



        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            switch (_Mode)
            {
                case enMode.PDstatus:
                    {
                        dt = clsPatientsDecisions.GetSinglePatientsDecisionsStatus(txtSearch.Text);
                        DGVpd.DataSource = dt;
                    }
                    break;
                case enMode.PDleftdays:
                    {
                        dt = clsPatientsDecisions.GetSinglePatientsDecisionsLeftDays(txtSearch.Text);
                        DGVpd.DataSource = dt;
                    }
                    break;
                case enMode.FindPatientDecision:
                    {
                        dt = clsPatientsDecisions.FindByPatientID(txtSearch.Text);
                        DGVpd.DataSource = dt;
                    }
                    break;
                default:
                    {

                    }
                    break;
            

            }

        }

        private void DGVpd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void textBox_TextChanged(object sender, EventArgs e)
        {
            ((Guna2TextBox)sender).Text = System.Text.RegularExpressions.Regex.Replace(((Guna2TextBox)sender).Text, "[^0-9]", ""); // يبدل طل الطتابة كاعدا الارقام من 0 الى 9 الى "" لا شئ يعنى يمسحهم

            ((Guna2TextBox)sender).SelectionStart = ((Guna2TextBox)sender).Text.Length; //ينقل المؤشر بعد الذف لاخر الكلمة

        }

    }
}
