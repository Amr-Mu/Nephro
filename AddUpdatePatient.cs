using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using BusinessLayer;
using Guna.UI2.WinForms;

namespace Nephro_WinForm
{//////////////////////////////////////////////////////////////////////////////////////
    public partial class AddUpdatePatient : Form
    {
      private  enum enMode { AddNew =0 , Update =1 , Delete = 2};
        private enMode _Mode = enMode.AddNew;
        private int _PatientID = -1;
        private string _IDCard = "";
        private  clsPatients _Patient;

        private bool _ValidIDCard = false;

        public AddUpdatePatient(int patientID)
        {
            InitializeComponent();
            _PatientID = patientID;

            if (_PatientID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
            {
                _Patient = clsPatients.Find(_PatientID);
                _Mode = enMode.Update;

            }
            btnSave.Click += btnSave_Click;
        }

        public AddUpdatePatient(int patientID , bool Delete)
        {
            InitializeComponent();
            _PatientID = patientID;
            _Patient = clsPatients.Find(_PatientID);
            _Mode = enMode.Delete;
           // btnSave.Click -= btnSave_Click;
            btnSave.Click += BtnDelete_Click;


        }

        public AddUpdatePatient(string idCard , bool delete)
        {
            InitializeComponent();
            _IDCard = idCard;
            _Patient = clsPatients.Find(_IDCard);

            if (_Patient != null)
                _PatientID = _Patient.ID;
            else
                _PatientID = -1;

            if (!delete)
            {
                // _PatientID = _Patient.ID;
                _Mode = enMode.Update;
                btnSave.Click += btnSave_Click;

            }
            else
            {
                // _PatientID = _Patient.ID;
                _Mode = enMode.Delete;
                btnSave.Click += BtnDelete_Click;
            }

        }

        private void AddUpdatePatient_Load(object sender, EventArgs e)
        {
            dtpIDCardExpDate.Value = DateTime.Now;

           _LoadData();
        }

        private Image ByteToImage (byte[] imgBytes)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   
        {
            Image img = null;
            if (imgBytes != null)
            {
                using (MemoryStream ms = new MemoryStream(imgBytes)) { img = Image.FromStream(ms); }
            }
            return img;
        }

        private void DeleteProperties()
        {
            this.BackColor = Color.Salmon;
            pnlTitle.FillColor = Color.DarkRed;
            btnClose.FillColor = Color.DarkRed;  btnClose.FillColor2 = Color.Red;
            btnSave.FillColor = Color.DarkRed;  btnSave.FillColor2 = Color.Red;

            lblIDValue.Text = _PatientID.ToString();
            txtFirstName.Text = _Patient.FirstName.ToString();
            txtLastName.Text = _Patient.LastName.ToString();
            txtPhoneNumber.Text = _Patient.PhoneNumber.ToString();
            txtAddress.Text = _Patient.Address.ToString();
            txtIDCard.Text = _Patient.IDCard.ToString();
            dtpIDCardExpDate.Value = _Patient.IDCardExpDate;
            pbImage.Image = ByteToImage(_Patient.Photo);
            cbIsDeceased.Checked = _Patient.IsDeceased;
            pnlTitle.Text = "Delete Patient";
           
            //////////
          txtFirstName.Enabled = false;
            txtLastName.Enabled = false;
            txtPhoneNumber.Enabled = false;
            txtAddress.Enabled = false;
            txtIDCard.Enabled = false;
            dtpIDCardExpDate.Enabled = false;
            llAddImage.Visible = false;
            llDeleteImage.Visible = false;
            btnSave.Text = "Delete";
            







        }

        private void _LoadData()
        {
            if (_Mode == enMode.AddNew)
            {
                _Patient = new clsPatients();
                pnlTitle.Text = "Add New Patient";
                cbIsDeceased.Visible = false;
                lblDeceased.Visible = false;
                return;
            }
           else if(_Mode == enMode.Delete)
            {
              //  _Patient = clsPatients.Find(_PatientID);
                if (_Patient == null)
                {
                    MessageBox.Show("There Is No Patient with ID = " + _PatientID);
                    this.Close();
                    return;
                }


                DeleteProperties();


                return;
            }

             //   _Patient = clsPatients.Find(_PatientID);

            if (_Patient == null)
            {
                MessageBox.Show("There Is No Patient with ID =  " + _PatientID);
                this.Close();

                return;
            }

           
                lblIDValue.Text = _PatientID.ToString();
                txtFirstName.Text = _Patient.FirstName.ToString();
                txtLastName.Text = _Patient.LastName.ToString();
                txtPhoneNumber.Text = _Patient.PhoneNumber.ToString();
                txtAddress.Text = _Patient.Address.ToString();
                txtIDCard.Text = _Patient.IDCard.ToString();
                dtpIDCardExpDate.Value = _Patient.IDCardExpDate;
                pbImage.Image = ByteToImage(_Patient.Photo);
                pnlTitle.Text = "Edit Patient";
                cbIsDeceased.Checked = _Patient.IsDeceased;
                if(pbImage.Image != null)
                {
                    llDeleteImage.Visible = true;
                }

            


        }


        private void btnSave_Click(object sender, EventArgs e)
        {              // ده بينادى جميع ايفينت الفاليديشن فى الفورم
            if (!this.ValidateChildren() || string.IsNullOrEmpty(txtIDCard.Text))
            {
                MessageBox.Show("Please Enter a Valid IDCard!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIDCard.Focus();

                return;
            }
                _Patient.FirstName = txtFirstName.Text;
                _Patient.LastName = txtLastName.Text;
                _Patient.PhoneNumber = txtPhoneNumber.Text;
                _Patient.Address = txtAddress.Text;
                _Patient.IDCard = txtIDCard.Text;
                _Patient.IDCardExpDate = dtpIDCardExpDate.Value;
                _Patient.IsDeceased = cbIsDeceased.Checked;
                if (pbImage.Image != null)
                {

                using (MemoryStream ms = new MemoryStream())
                {
                    Bitmap bmp = new Bitmap(pbImage.Image);
                    bmp.Save(ms,System.Drawing.Imaging.ImageFormat.Jpeg);
                    _Patient.Photo = ms.ToArray();
                }

                }
                else
                {
                    _Patient.Photo = null;
                }

                if (_Patient.Save())
                {
                    MessageBox.Show("Data Saved Successfully");
                    _Mode = enMode.Update;
                    lblIDValue.Text = _Patient.ID.ToString();
                    pnlTitle.Text = "Edit Patient";
                }
                else
                {
                    MessageBox.Show("Error : Data Not Saved");
                }
            
           

        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {

            if (!CheckPassword())
                return;

            var result = MessageBox.Show("Are You Sure You Want To Delete This Patient ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _Patient.Delete_Patient();


                   MessageBox.Show("Patient Deleted Successfully");
                    this.Close();
                }
               catch(Exception ex) 
                {

                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }





        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void llAddImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           // openFileDialog1.InitialDirectory = @"C:\Users\amrme\OneDrive\Desktop";
            openFileDialog1.Title = "Select Patient Image";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog1.FilterIndex = 1;
           // openFileDialog1.DefaultExt = "jpg";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                //pbImage.Image = Image.FromFile(selectedFilePath);
                //or
                pbImage.Load(selectedFilePath);

                llDeleteImage.Visible = true;

            }
        }

        private void llDeleteImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbImage.Image = null;
            llDeleteImage.Visible = false;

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

        private void txtIDCard_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (txtIDCard.Text.Trim().Length != 14)
            {

                errorProvider1.SetError(txtIDCard, "Invalid  IDCard !");
                _ValidIDCard = false;
               

            }
            else
            {
                _ValidIDCard = true;
                errorProvider1.Clear();


            }

        }


        private void textBox_TextChanged(object sender, EventArgs e)
        {
            ((Guna2TextBox)sender).Text = System.Text.RegularExpressions.Regex.Replace(((Guna2TextBox)sender).Text, "[^0-9]", ""); // يبدل طل الطتابة كاعدا الارقام من 0 الى 9 الى "" لا شئ يعنى يمسحهم

            ((Guna2TextBox)sender).SelectionStart = ((Guna2TextBox)sender).Text.Length; //ينقل المؤشر بعد الذف لاخر الكلمة

        }



       


    }
}
