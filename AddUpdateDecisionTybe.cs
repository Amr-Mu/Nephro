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
    public partial class AddUpdateDecisionTybe : Form
    {
        Decisions ds ;

        public enum enMode { AddNew = -1, Update = 0 };

      private  enMode _Mode = enMode.AddNew;


        public AddUpdateDecisionTybe(int mode)
        {
            InitializeComponent();
            _Mode = (enMode)mode;
        }

        private void AddUpdateDecisionTybe_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
                cbDecisionTybe.Visible = false;
            ds = new Decisions();
           
            if(_Mode == enMode.Update)
                pnlTitle.Text = "Edit Decision Tybe";

            _LoadDecisionsInComboBox();

        }



        //private void _LoadDecisionsInComboBox()
        //{
        //    cbDecisionTybe.DataSource = Decisions.GetAllDecisions();
        //    cbDecisionTybe.DisplayMember = "Tybe"; //من أي عمود تريد أن يستخدم الكومبو بوكس ليعرض اسمه يعنى هيتملى ببينات عمود الTybe
        //    cbDecisionTybe.ValueMember = "ID"; // الخاصية التي تحدد القيمة الحقيقية التي سيتم حفظها أو التعامل بها برمجيًا --cbDecisionType.SelectedValue  يرجع رقم الـ ID

        //    cbDecisionTybe.SelectedIndex = 0; // عشان ميختارش حاجة افتراضى

        //}


        private void _LoadDecisionsInComboBox()
        {
            


            DataTable dt = Decisions.GetAllDecisions();

            foreach (DataRow dr in dt.Rows)
            {
               cbDecisionTybe.Items.Add(dr["Tybe"].ToString());
            }
           
            cbDecisionTybe.SelectedIndex = -1;

           
        }







        private void cbDecisionTybe_SelectedIndexChanged(object sender, EventArgs e)
        {
            var val = cbDecisionTybe.Text;
            if (val == null) return;

            ds = Decisions.Find(cbDecisionTybe.Text.ToString());
            if (ds != null)
            {
                lblIDvalue.Text = ds.ID.ToString();
                txtDuration.Text = ds.Duration.ToString();
                txtDecisionTybe.Text = ds.Tybe.ToString();
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!CheckPassword())
            {
                return;
            }

            if (string.IsNullOrEmpty(txtDecisionTybe.Text) || string.IsNullOrEmpty(txtDuration.Text))
            {
                return;
            }
            else
            {
                ds.Tybe = txtDecisionTybe.Text;
                ds.Duration = Convert.ToInt32(txtDuration.Text);
            }

            if (ds.Save())
            {
                MessageBox.Show("Data Saved Successfully");
                pnlTitle.Text = "Edit Decision Tybe";
                _Mode = enMode.Update;
                lblIDvalue.Text = ds.ID.ToString();
            }
            else
            {
                MessageBox.Show("Error : Data Not Saved");
            }

        }


        private bool CheckPassword()
        {

            PassWord passWord = new PassWord();
            passWord.StartPosition = FormStartPosition.Manual;
            passWord.Location = new Point(400, 250);

            if (passWord.ShowDialog() == DialogResult.OK)
            {
                return true;
            }
            return false;


        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
