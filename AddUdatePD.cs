using BusinessLayer;
using Guna.UI2.WinForms;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Nephro_WinForm
{
    public partial class AddUpdatePD : Form
    {
        public enum enMode { AddNew =0 , Update =1 , Delete =2 };

        private enMode _Mode = enMode.AddNew;

        private clsPatientsDecisions _PatientDecision;
        private int _PatientDecisionID = -1;

        private bool _ValidIDCard = false;
        private clsPatients _PatientInfo;

        public AddUpdatePD()
        {
            InitializeComponent();
        }

        public AddUpdatePD(int patientdecision, bool delete = false)
        {
            InitializeComponent();
            _PatientDecisionID = patientdecision;

            if (_PatientDecisionID == -1)
            {
                _Mode = enMode.AddNew;
                _PatientDecision = new clsPatientsDecisions();
                btnSave.Click += btnSave_Click;

            }
            else
            {
                if (delete)
                { _Mode = enMode.Delete;
                    _PatientDecision = clsPatientsDecisions.Find(_PatientDecisionID);
                    btnSave.Click += btnDelete_Click;
                }
                else
                { _Mode = enMode.Update;
                    
                   
                        _PatientDecision = clsPatientsDecisions.Find(_PatientDecisionID);
                    
               
                    btnSave.Click += btnSave_Click;

                }
            }


        }

        private void _FillDecisionTybeComboBox()
        {
            try
            {
                DataTable dt = Decisions.GetAllDecisions();
                foreach (DataRow row in dt.Rows)
                {
                    cbDecisionTybe.Items.Add(row["Tybe"]);

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Decision Types: " + ex.Message);
                return;
            }

           

        }

        private void _LoadData()
        {
            _FillDecisionTybeComboBox();
            cbDecisionTybe.SelectedIndex = 0;

            if (_Mode == enMode.AddNew)
            {
                return;
            }
            else if(_Mode == enMode.Update)
            {
                if (_PatientDecision == null)
                {
                    MessageBox.Show("There Is No Decision with ID =  " + _PatientDecisionID);
                    this.Close();

                    return;
                }
                lblTitle.Text = "Editing Decision";

                lblIDValue.Text = _PatientDecisionID.ToString();
                txtPateintID.Text = clsPatients.Find(_PatientDecision.PatientID).IDCard;
                cbDecisionTybe.SelectedIndex = cbDecisionTybe.FindString(Decisions.Find(_PatientDecision.DecisionID).Tybe);
                txtNotes.Text = _PatientDecision.Notes;
                dtpStartDate.Value = _PatientDecision.StartDate;

                _PatientInfo = clsPatients.Find(txtPateintID.Text.Trim());
                Patient_Info(_PatientInfo);
                pnlPatientInfo.Visible = true;

                //  txtPateintID.Enabled = false;

            }
            else
            {
                if (_PatientDecision == null)
                {
                    MessageBox.Show("There Is No Decision with ID =  " + _PatientDecisionID);
                    this.Close();

                    return;
                }
                lblTitle.Text = "Delete Decision";
                btnSave.Text = "Delete";

                lblIDValue.Text = _PatientDecisionID.ToString();
                txtPateintID.Text = clsPatients.Find(_PatientDecision.PatientID).IDCard;
                cbDecisionTybe.SelectedIndex = cbDecisionTybe.FindString(Decisions.Find(_PatientDecision.DecisionID).Tybe);
                txtNotes.Text = _PatientDecision.Notes;
                dtpStartDate.Value = _PatientDecision.StartDate;

                txtPateintID.Enabled = false;
                cbDecisionTybe.Enabled = false;
                txtNotes.Enabled = false;
                dtpStartDate.Enabled = false;

                this.BackColor = Color.Pink;
                btnClose.FillColor = Color.DeepPink;
                btnClose.FillColor2 = Color.LightPink;

                btnSave.FillColor = Color.DeepPink;
                btnSave.FillColor2 = Color.LightPink;

                pnlTitle.FillColor = Color.DeepPink;
                pnlTitle.FillColor2 = Color.LightPink;
                pnlTitle.FillColor3 = Color.Pink;
                pnlTitle.FillColor4 = Color.LightPink;

                dtpStartDate.FillColor = Color.DeepPink;


                


                _PatientInfo = clsPatients.Find(txtPateintID.Text.Trim());
                Patient_Info(_PatientInfo);
                pnlPatientInfo.Visible = true;





            }





        }




        private void AddUdatePD_Load(object sender, EventArgs e)
        {
            txtPatientName.RightToLeft = RightToLeft.Yes;
            txtPatientName.TextAlignment = ContentAlignment.MiddleRight;
            
            dtpStartDate.Value = DateTime.Now;
              _LoadData();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           
                if (!this.ValidateChildren() || string.IsNullOrEmpty(txtPateintID.Text))
                {
                    MessageBox.Show("Please Enter a Valid ID Card!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPateintID.Focus();

                    return;
                }
            

            _PatientDecision.PatientID = clsPatients.Find(txtPateintID.Text.Trim()).ID;

            _PatientDecision.DecisionID = Decisions.Find(cbDecisionTybe.SelectedItem.ToString()).ID;
            _PatientDecision.Notes = txtNotes.Text.Trim();
            _PatientDecision.StartDate = dtpStartDate.Value;

            if(_PatientDecision.Save())
            {
                if (_Mode == enMode.AddNew)
                {
                    MessageBox.Show("Decision added successfully.");
                }
                else
                {
                    MessageBox.Show("Decision updated successfully.");
                }
            }
            else
            {
                MessageBox.Show("Error! Not Saved ");
            }

            _Mode = enMode.Update;
            lblTitle.Text = "Editing Decision";
            lblIDValue.Text = _PatientDecision.ID.ToString();
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are You Sure You Want To Delete This Decision ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_PatientDecision == null)
                    {
                        MessageBox.Show("No decision loaded. _PatientDecisionID=" + _PatientDecisionID);
                        return;
                    }

                    if (_PatientDecision.Delete())
                    {
                        MessageBox.Show("Decision deleted successfully.");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Delete() returned false. Check clsPatientsDecisions.Delete implementation, DB constraints, and connection string.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private Image ByteToImage(byte[] imgBytes)
        {
            Image img = null;
            if (imgBytes != null)
            {
                using (MemoryStream ms = new MemoryStream(imgBytes)) { img = Image.FromStream(ms); }
            }
            return img;
        }

        private void Patient_Info(clsPatients info)
        {
            if(info.Photo != null)
                pbPhoto.Image = ByteToImage(info.Photo);

            txtPatientName.Text =  info.FirstName + " " + info.LastName;
        }

        private void txtPateintID_Validating(object sender, CancelEventArgs e)
        {
            if (clsPatients.Find(txtPateintID.Text.Trim()) == null || txtPateintID.Text.Trim().Length != 14) 
            {

                errorProvider1.SetError(txtPateintID, "Invalid Patient ID Card !");
                _ValidIDCard = false;
                pnlPatientInfo.Visible = false;

            }
           else
            {
                _ValidIDCard = true;
                errorProvider1.Clear();
                _PatientInfo = clsPatients.Find(txtPateintID.Text.Trim());
                Patient_Info(_PatientInfo);
                pnlPatientInfo.Visible = true;

            }


        }


        private void textBox_TextChanged(object sender, EventArgs e)
        {
            ((Guna2TextBox)sender).Text = System.Text.RegularExpressions.Regex.Replace(((Guna2TextBox)sender).Text, "[^0-9]", ""); // يبدل طل الطتابة كاعدا الارقام من 0 الى 9 الى "" لا شئ يعنى يمسحهم

            ((Guna2TextBox)sender).SelectionStart = ((Guna2TextBox)sender).Text.Length; //ينقل المؤشر بعد الذف لاخر الكلمة

        }

        

        //private void txtPateintID_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if(e.KeyCode == Keys.Enter)
        //    {



        //    }


        //}
    }
}
