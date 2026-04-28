using BusinessLayer;
using Guna.UI2.WinForms;
using System;
using System.Windows.Forms;

namespace Nephro_WinForm
{
 
    public partial class FindPD : Form
    {
        public enum enMode { Update = 0, Delete = 1 };
        private enMode _Mode = enMode.Update;

        public FindPD(int mode)
        {
            InitializeComponent();
            _Mode = (enMode)mode;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (!clsPatientsDecisions.IsPDExist(Convert.ToInt32(txtsearch.Text)))
                {
                    MessageBox.Show(" Decision ID not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {

                    if (_Mode == enMode.Update)
                    {

                        AddUpdatePD frmPD = new AddUpdatePD(Convert.ToInt32(txtsearch.Text), false);
                        frmPD.ShowDialog();

                    }
                    else if (_Mode == enMode.Delete)
                    {

                        AddUpdatePD frmPD = new AddUpdatePD(Convert.ToInt32(txtsearch.Text), true);
                        frmPD.ShowDialog();

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

        }                                                     

        private void FindPD_Load(object sender, EventArgs e)
        {

        }


        private void textBox_TextChanged(object sender, EventArgs e)
        {
            ((Guna2TextBox)sender).Text = System.Text.RegularExpressions.Regex.Replace(((Guna2TextBox)sender).Text, "[^0-9]", ""); // يبدل طل الطتابة كاعدا الارقام من 0 الى 9 الى "" لا شئ يعنى يمسحهم

            ((Guna2TextBox)sender).SelectionStart = ((Guna2TextBox)sender).Text.Length; //ينقل المؤشر بعد الذف لاخر الكلمة

        }






    }
}
