namespace ResponsiJunpro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_Logo = new Label();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            btn_Insert = new Button();
            btn_Edit = new Button();
            btn_Delete = new Button();
            label3 = new Label();
            label4 = new Label();
            lbl_KaryawanTerpilih = new Label();
            dgv_karyawan = new DataGridView();
            btn_LoadData = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_karyawan).BeginInit();
            SuspendLayout();
            //
            // lbl_Logo
            //
            lbl_Logo.BackColor = Color.Azure;
            lbl_Logo.Font = new Font("Times New Roman", 14F, FontStyle.Bold | FontStyle.Italic);
            lbl_Logo.Location = new Point(20, 42);
            lbl_Logo.Name = "lbl_Logo";
            lbl_Logo.Size = new Size(100, 60);
            lbl_Logo.TabIndex = 0;
            lbl_Logo.Text = "LogoKu!";
            lbl_Logo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(45, 125);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 1;
            label1.Text = "Nama Karyawan  :";
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new Point(45, 163);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 3;
            label2.Text = "Dep. Karyawan   :";
            //
            // textBox1
            //
            textBox1.Location = new Point(161, 120);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(236, 23);
            textBox1.TabIndex = 2;
            //
            // comboBox1
            //
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(161, 157);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(236, 23);
            comboBox1.TabIndex = 4;
            //
            // btn_Insert
            //
            btn_Insert.BackColor = Color.FromArgb(192, 255, 192);
            btn_Insert.Location = new Point(47, 203);
            btn_Insert.Name = "btn_Insert";
            btn_Insert.Size = new Size(110, 45);
            btn_Insert.TabIndex = 5;
            btn_Insert.Text = "Insert";
            btn_Insert.UseVisualStyleBackColor = false;
            btn_Insert.Click += btn_Insert_Click;
            //
            // btn_Edit
            //
            btn_Edit.BackColor = Color.PowderBlue;
            btn_Edit.Location = new Point(202, 203);
            btn_Edit.Name = "btn_Edit";
            btn_Edit.Size = new Size(105, 45);
            btn_Edit.TabIndex = 6;
            btn_Edit.Text = "Edit";
            btn_Edit.UseVisualStyleBackColor = false;
            btn_Edit.Click += btn_Edit_Click;
            //
            // btn_Delete
            //
            btn_Delete.BackColor = Color.FromArgb(255, 192, 192);
            btn_Delete.Location = new Point(347, 203);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(113, 45);
            btn_Delete.TabIndex = 7;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = false;
            btn_Delete.Click += btn_Delete_Click;
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Location = new Point(564, 100);
            label3.Name = "label3";
            label3.Size = new Size(95, 90);
            label3.TabIndex = 8;
            label3.Text = "ID Departemen\r\nHR : HR\r\nENG : Engineer\r\nDEV : Developer\r\nPM : Product M\r\nFIN : Finance";
            //
            // label4
            //
            label4.AutoSize = true;
            label4.Location = new Point(499, 257);
            label4.Name = "label4";
            label4.Size = new Size(128, 15);
            label4.TabIndex = 9;
            label4.Text = "ID Karyawan yang dipilih:";
            //
            // lbl_KaryawanTerpilih
            //
            lbl_KaryawanTerpilih.AutoSize = true;
            lbl_KaryawanTerpilih.Location = new Point(631, 257);
            lbl_KaryawanTerpilih.Name = "lbl_KaryawanTerpilih";
            lbl_KaryawanTerpilih.Size = new Size(0, 15);
            lbl_KaryawanTerpilih.TabIndex = 10;
            //
            // dgv_karyawan
            //
            dgv_karyawan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_karyawan.Location = new Point(45, 287);
            dgv_karyawan.Name = "dgv_karyawan";
            dgv_karyawan.ReadOnly = true;
            dgv_karyawan.Size = new Size(692, 148);
            dgv_karyawan.TabIndex = 11;
            dgv_karyawan.CellClick += dgv_karyawan_CellClick;
            //
            // btn_LoadData
            //
            btn_LoadData.BackColor = Color.LightSkyBlue;
            btn_LoadData.Location = new Point(624, 453);
            btn_LoadData.Name = "btn_LoadData";
            btn_LoadData.Size = new Size(110, 25);
            btn_LoadData.TabIndex = 12;
            btn_LoadData.Text = "Load Data";
            btn_LoadData.UseVisualStyleBackColor = false;
            btn_LoadData.Click += btn_LoadData_Click;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(784, 501);
            Controls.Add(btn_LoadData);
            Controls.Add(dgv_karyawan);
            Controls.Add(lbl_KaryawanTerpilih);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btn_Delete);
            Controls.Add(btn_Edit);
            Controls.Add(btn_Insert);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lbl_Logo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_karyawan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Logo;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Button btn_Insert;
        private Button btn_Edit;
        private Button btn_Delete;
        private Label label3;
        private Label label4;
        private Label lbl_KaryawanTerpilih;
        private DataGridView dgv_karyawan;
        private Button btn_LoadData;
    }
}
