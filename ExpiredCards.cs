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
    public partial class ExpiredCards : Form
    {
        public ExpiredCards()
        {
            InitializeComponent();
        }

        private void ExpiredCards_Load(object sender, EventArgs e)
        {

        }


        private void btnMonth_Click(object sender, EventArgs e)
        {
            DataTable dt = clsPatients.CardsEndsThisMonth();
            if (dt.Rows.Count > 0)
            {
                btnMonth.FillColor = Color.Blue;
                btnYear.FillColor = Color.White;
                dgvExpiredCards.DataSource = dt;
                dgvExpiredCards.FirstDisplayedScrollingRowIndex = 0;
                dgvExpiredCards.AutoGenerateColumns = true;
                dgvExpiredCards.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            }

        }

        private void btnYear_Click(object sender, EventArgs e)
        {
            DataTable dt = clsPatients.CardsEndsThisYear();
            if (dt.Rows.Count > 0)
            {
                btnMonth.FillColor = Color.White;
                btnYear.FillColor = Color.Blue;
                dgvExpiredCards.DataSource = dt;
                dgvExpiredCards.FirstDisplayedScrollingRowIndex = 0;
                dgvExpiredCards.AutoGenerateColumns = true;
                dgvExpiredCards.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            }

        }

        private void dgvExpiredCards_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
