namespace Nephro_WinForm
{
    partial class AddUpdateDecisionTybe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddUpdateDecisionTybe));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.cbDecisionTybe = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblIDvalue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblDecisionTybe = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblDuration = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlTitle = new Guna.UI2.WinForms.Guna2Chip();
            this.txtDuration = new System.Windows.Forms.MaskedTextBox();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.txtDecisionTybe = new Guna.UI2.WinForms.Guna2TextBox();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 15;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // cbDecisionTybe
            // 
            this.cbDecisionTybe.BackColor = System.Drawing.Color.Transparent;
            this.cbDecisionTybe.BorderRadius = 10;
            this.cbDecisionTybe.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbDecisionTybe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDecisionTybe.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbDecisionTybe.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbDecisionTybe.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbDecisionTybe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbDecisionTybe.ItemHeight = 30;
            this.cbDecisionTybe.Location = new System.Drawing.Point(565, 156);
            this.cbDecisionTybe.Name = "cbDecisionTybe";
            this.cbDecisionTybe.Size = new System.Drawing.Size(203, 36);
            this.cbDecisionTybe.TabIndex = 1;
            this.cbDecisionTybe.SelectedIndexChanged += new System.EventHandler(this.cbDecisionTybe_SelectedIndexChanged);
            // 
            // lblIDvalue
            // 
            this.lblIDvalue.BackColor = System.Drawing.Color.Transparent;
            this.lblIDvalue.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIDvalue.Location = new System.Drawing.Point(248, 156);
            this.lblIDvalue.Name = "lblIDvalue";
            this.lblIDvalue.Size = new System.Drawing.Size(43, 26);
            this.lblIDvalue.TabIndex = 2;
            this.lblIDvalue.Text = " ?  ?  ?";
            // 
            // lblID
            // 
            this.lblID.BackColor = System.Drawing.Color.Transparent;
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(35, 156);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(98, 26);
            this.lblID.TabIndex = 3;
            this.lblID.Text = "Decision ID";
            // 
            // lblDecisionTybe
            // 
            this.lblDecisionTybe.BackColor = System.Drawing.Color.Transparent;
            this.lblDecisionTybe.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDecisionTybe.Location = new System.Drawing.Point(35, 243);
            this.lblDecisionTybe.Name = "lblDecisionTybe";
            this.lblDecisionTybe.Size = new System.Drawing.Size(108, 23);
            this.lblDecisionTybe.TabIndex = 4;
            this.lblDecisionTybe.Text = "Decision Tybe";
            // 
            // lblDuration
            // 
            this.lblDuration.BackColor = System.Drawing.Color.Transparent;
            this.lblDuration.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDuration.Location = new System.Drawing.Point(35, 358);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(70, 23);
            this.lblDuration.TabIndex = 5;
            this.lblDuration.Text = "Duration";
            // 
            // pnlTitle
            // 
            this.pnlTitle.BorderColor = System.Drawing.Color.Peru;
            this.pnlTitle.FillColor = System.Drawing.Color.BurlyWood;
            this.pnlTitle.Font = new System.Drawing.Font("Traditional Arabic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTitle.ForeColor = System.Drawing.Color.White;
            this.pnlTitle.IsClosable = false;
            this.pnlTitle.Location = new System.Drawing.Point(248, 30);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(317, 42);
            this.pnlTitle.TabIndex = 6;
            this.pnlTitle.Text = "Add New Tybe";
            // 
            // txtDuration
            // 
            this.txtDuration.Location = new System.Drawing.Point(237, 358);
            this.txtDuration.Mask = "999";
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(203, 20);
            this.txtDuration.TabIndex = 7;
            // 
            // btnClose
            // 
            this.btnClose.BorderRadius = 10;
            this.btnClose.BorderThickness = 1;
            this.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClose.FillColor = System.Drawing.Color.BurlyWood;
            this.btnClose.Font = new System.Drawing.Font("Microsoft New Tai Lue", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(693, 373);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(87, 41);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 10;
            this.btnSave.BorderThickness = 1;
            this.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSave.FillColor = System.Drawing.Color.BurlyWood;
            this.btnSave.Font = new System.Drawing.Font("Microsoft New Tai Lue", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(555, 373);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(82, 41);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtDecisionTybe
            // 
            this.txtDecisionTybe.BorderRadius = 10;
            this.txtDecisionTybe.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDecisionTybe.DefaultText = "";
            this.txtDecisionTybe.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDecisionTybe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDecisionTybe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDecisionTybe.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDecisionTybe.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDecisionTybe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDecisionTybe.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDecisionTybe.Location = new System.Drawing.Point(237, 241);
            this.txtDecisionTybe.Name = "txtDecisionTybe";
            this.txtDecisionTybe.PlaceholderText = "";
            this.txtDecisionTybe.SelectedText = "";
            this.txtDecisionTybe.Size = new System.Drawing.Size(200, 36);
            this.txtDecisionTybe.TabIndex = 10;
            // 
            // AddUpdateDecisionTybe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtDecisionTybe);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtDuration);
            this.Controls.Add(this.pnlTitle);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.lblDecisionTybe);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.lblIDvalue);
            this.Controls.Add(this.cbDecisionTybe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AddUpdateDecisionTybe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddUpdateDecisionTybe";
            this.Load += new System.EventHandler(this.AddUpdateDecisionTybe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2ComboBox cbDecisionTybe;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDuration;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDecisionTybe;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblIDvalue;
        private Guna.UI2.WinForms.Guna2Chip pnlTitle;
        private System.Windows.Forms.MaskedTextBox txtDuration;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2TextBox txtDecisionTybe;
    }
}