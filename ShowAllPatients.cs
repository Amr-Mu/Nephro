using BusinessLayer;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Nephro_WinForm
{

    public partial class ShowAllPatients : Form
    {

        Form imgPreviewForm = null;
        PictureBox imgPreviewBox;

        public ShowAllPatients()
        {
            InitializeComponent();

            


        }

        

        private void ShowAllPatients_Load(object sender, EventArgs e)
        {
            DataTable dt = clsPatients.GetAllContact();
            if (dt.Rows.Count < 1)
            { 
                MessageBox.Show("No Patinets Found!", "Empty!", MessageBoxButtons.OK, MessageBoxIcon.Information);
              return;
               // this.Dispose();
            }

            DataGridViewAllPatients.AutoGenerateColumns = true;



            DataGridViewAllPatients.DataSource = dt;
            DataGridViewAllPatients.Columns["IsDeceased"].ReadOnly = true;
            DataGridViewAllPatients.Columns["IsDeceased"].HeaderText = "Deceased?";
            DataGridViewAllPatients.FirstDisplayedScrollingRowIndex = 0; // بيخلى اول صف يظهر هو رقم صفر يعنى الاول عشان لو كنت عامل سكرول قبل كده وبعدين عملت ريلود او ريفريش يظهر اول صف مش الصف اللى كنت واقف عليه
            // لعمل ريفريش DataGridViewAllpatients.Refresh  ده مش بيجيب بيانات جديدة من الداتابيز بس بيعييد رسسم الجريد 
            //لعمل ريلود DataGridViewAllPatients.DataSource=dt; لو مسحت مريض مش هيظهر فى الريفريش وهيظهر فى الريلود

            ///////////// make button column view photos

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            btn.Name = "ShowPhoto";
            btn.HeaderText = "Photo";
            btn.Text = "View";
            btn.UseColumnTextForButtonValue = true; // بيخلى الرز يظهر عليه  التيكست بتاعه اللى هو view
            if(!DataGridViewAllPatients.Columns.Contains("ShowPhoto"))
            {
                DataGridViewAllPatients.Columns.Add(btn);
            }
            /////////////

          //  ((DataGridViewImageColumn)DataGridViewAllPatients.Columns["Photo"]).ImageLayout = DataGridViewImageCellLayout.Zoom;

            // DataGridViewAllPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //   DataGridViewAllPatients.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
           DataGridViewAllPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize; //  عشان صف الاسامى بتاع الاعمده اللى فى الاول يظهر

         


        }



        private Image ByteToImage(byte[] imgBytes)
        {
            if (imgBytes != null)
            {
                Image img = null;
                using (MemoryStream ms = new MemoryStream(imgBytes)) { img = Image.FromStream(ms); }

                return img;
            }
            else { return null; }
        }



        private void dataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (imgPreviewForm == null) //  عشان لو ضغطت تانى من غير ماتشيل المؤشر مايفتحهاش تانى
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var col = DataGridViewAllPatients.Columns[e.ColumnIndex];

                    // تأكد إن العمود فعلاً هو عمود الصور
                    if (col.Name == "ShowPhoto")
                    {
                        int id = Convert.ToInt32(DataGridViewAllPatients.CurrentRow.Cells["ID"].Value);
                        Image img = ByteToImage(clsPatients.GetPhoto(id));
                        if (img == null)
                            return;

                        imgPreviewForm = new Form();
                        imgPreviewForm.FormBorderStyle = FormBorderStyle.None;
                        imgPreviewForm.StartPosition = FormStartPosition.Manual;
                        imgPreviewForm.TopMost = true;
                        imgPreviewForm.BackColor = Color.Black;

                        imgPreviewBox = new PictureBox();
                        imgPreviewBox.Image = img;
                        imgPreviewBox.SizeMode = PictureBoxSizeMode.Zoom;
                        imgPreviewBox.Dock = DockStyle.Fill;

                        imgPreviewForm.Controls.Add(imgPreviewBox);

                        // حجم النافذة حسب حجم الصورة (بس محدود)
                        int width = Math.Min(300, img.Width);
                        int height = Math.Min(300, img.Height);
                        imgPreviewForm.Size = new Size(width, height);

                        // المكان بجانب الماوس
                        Point p = Cursor.Position;
                        p.Offset(-200, 20);
                        imgPreviewForm.Location = p;

                        imgPreviewForm.Show();
                    }
                }
            }
        }

        private void dataGridView1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            imgPreviewForm?.Close();
            imgPreviewForm = null;
            imgPreviewBox = null;
        }
























    }
}
