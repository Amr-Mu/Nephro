using BusinessLayer;
using Guna.UI2.WinForms;
using System;
using System.Windows.Forms;


namespace Nephro_WinForm
{
    public partial class Find : Form
    {
     public  enum enMode { Update = 0, Delete = 1 };
        private enMode _Mode = enMode.Update;

      //  private int _PatientID ;
      //  private int IDCard ;

        public Find(int mode)
        {
            InitializeComponent();
            _Mode =(enMode) mode;
        }

        private void Find_Load(object sender, EventArgs e)
        {

        }



        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPatientID.Text))
            {
                if (clsPatients.IsPatient_Exist(Convert.ToInt32(txtPatientID.Text)))
                {
                    if (_Mode == enMode.Update)
                    {
                        AddUpdatePatient frm = new AddUpdatePatient(Convert.ToInt32(txtPatientID.Text));
                        frm.ShowDialog();
                       // this.Close();
                    }
                    else if (_Mode == enMode.Delete)
                    {
                        AddUpdatePatient frm = new AddUpdatePatient(Convert.ToInt32(txtPatientID.Text), true);
                        frm.ShowDialog();
                       // this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Patient not found!", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            else if (!string.IsNullOrEmpty(txtIDCard.Text))
            {
                if (clsPatients.IsPatient_Exist(txtIDCard.Text))
                {
                    if (_Mode == enMode.Update)
                    {
                        AddUpdatePatient frm = new AddUpdatePatient(txtIDCard.Text, false);
                        frm.ShowDialog();
                      //  this.Close();
                    }
                    else if (_Mode == enMode.Delete)
                    {
                        AddUpdatePatient frm = new AddUpdatePatient(txtIDCard.Text, true);
                        frm.ShowDialog();
                      // this.Close();

                    }

                }
                else
                {
                    MessageBox.Show("ID Card not found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please enter Patient ID or ID Card to search.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }




        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void textBox_TextChanged(object sender, EventArgs e)
        {
            ((Guna2TextBox)sender).Text = System.Text.RegularExpressions.Regex.Replace(((Guna2TextBox)sender).Text, "[^0-9]", ""); // يبدل طل الطتابة كاعدا الارقام من 0 الى 9 الى "" لا شئ يعنى يمسحهم

            ((Guna2TextBox)sender).SelectionStart = ((Guna2TextBox)sender).Text.Length; //ينقل المؤشر بعد الذف لاخر الكلمة

        }




    }
}
