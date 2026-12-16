using System.Data;
using Npgsql;

namespace ResponsiJunpro
{
    public partial class Form1 : Form //Ini Inheritance
    {
        //Encapsulation
        private NpgsqlConnection conn;
        private string connString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=Responsi";
        private string sql = "";
        private NpgsqlCommand cmd;
        private DataTable dt;

        public Form1()
        {
            InitializeComponent();
            PasangLogo();
            // SusunTampilanApi();
            // IsiAutocomplete();
        }

        // API Cek Ongkir (Modul 10), belum aktif
        /*
        private readonly IApiService api = new Api(); //Abstraksi

        private GroupBox grpOngkir = new GroupBox();
        private TextBox tbAsal = new TextBox();
        private TextBox tbTujuan = new TextBox();
        private TextBox tbBerat = new TextBox();
        private RadioButton rbPos = new RadioButton();
        private RadioButton rbJne = new RadioButton();
        private RadioButton rbTiki = new RadioButton();
        private Button btnCekHarga = new Button();
        private GroupBox grpHasil = new GroupBox();
        private Label lblHasil = new Label();

        private void SusunTampilanApi()
        {
            ClientSize = new Size(1110, ClientSize.Height);

            grpOngkir.Text = "Cek Harga Ongkir";
            grpOngkir.SetBounds(800, 20, 290, 440);
            Controls.Add(grpOngkir);

            grpOngkir.Controls.Add(new Label { Text = "Kota / Kabupaten Asal", Location = new Point(15, 25), AutoSize = true });
            tbAsal.SetBounds(15, 45, 260, 23);
            grpOngkir.Controls.Add(tbAsal);

            grpOngkir.Controls.Add(new Label { Text = "Kota / Kabupaten Tujuan", Location = new Point(15, 80), AutoSize = true });
            tbTujuan.SetBounds(15, 100, 260, 23);
            grpOngkir.Controls.Add(tbTujuan);

            grpOngkir.Controls.Add(new Label { Text = "Berat (gram)", Location = new Point(15, 135), AutoSize = true });
            tbBerat.SetBounds(15, 155, 260, 23);
            grpOngkir.Controls.Add(tbBerat);

            rbPos.Text = "POS"; rbPos.SetBounds(15, 190, 60, 24);
            rbJne.Text = "JNE"; rbJne.SetBounds(85, 190, 60, 24); rbJne.Checked = true;
            rbTiki.Text = "TIKI"; rbTiki.SetBounds(155, 190, 60, 24);
            grpOngkir.Controls.AddRange(new Control[] { rbPos, rbJne, rbTiki });

            btnCekHarga.Text = "Cek Harga Layanan";
            btnCekHarga.SetBounds(15, 225, 260, 30);
            btnCekHarga.Click += btnCekHarga_Click;
            grpOngkir.Controls.Add(btnCekHarga);

            grpHasil.Text = "Detail Layanan";
            grpHasil.SetBounds(15, 270, 260, 155);
            lblHasil.SetBounds(10, 22, 240, 125);
            grpHasil.Controls.Add(lblHasil);
            grpOngkir.Controls.Add(grpHasil);
        }

        private void IsiAutocomplete()
        {
            try
            {
                List<string> daftar = api.GetDaftarNama();
                foreach (string nama in daftar)
                {
                    tbAsal.AutoCompleteCustomSource.Add(nama);
                    tbTujuan.AutoCompleteCustomSource.Add(nama);
                }
                tbAsal.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                tbAsal.AutoCompleteSource = AutoCompleteSource.CustomSource;
                tbTujuan.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                tbTujuan.AutoCompleteSource = AutoCompleteSource.CustomSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat daftar dari API: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCekHarga_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbBerat.Text, out int berat) || berat <= 0)
            {
                MessageBox.Show("Berat harus berupa angka lebih dari 0!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kurir = rbPos.Checked ? "pos" : rbTiki.Checked ? "tiki" : "jne";

            try
            {
                int idAsal = api.GetIdByNama(tbAsal.Text);
                int idTujuan = api.GetIdByNama(tbTujuan.Text);
                if (idAsal == -1 || idTujuan == -1)
                {
                    MessageBox.Show("Kota asal / tujuan tidak ditemukan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<string> daftarLayanan = api.GetLayanan(idAsal, idTujuan, berat, kurir);
                TampilkanDaftar(daftarLayanan);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TampilkanDaftar(List<string> daftarLayanan)
        {
            lblHasil.Text = "";
            foreach (string layanan in daftarLayanan)
            {
                lblHasil.Text += "- " + layanan + "\n";
            }
        }
        */

        // Ganti logo dengan logo.png dan ikon dengan logo.ico
        private void PasangLogo()
        {
            string fileLogo = Path.Combine(AppContext.BaseDirectory, "logo.png");
            string fileIkon = Path.Combine(AppContext.BaseDirectory, "logo.ico");

            if (File.Exists(fileLogo))
            {
                PictureBox pic_Logo = new PictureBox();
                pic_Logo.Name = "pic_Logo";
                pic_Logo.Location = lbl_Logo.Location;
                pic_Logo.Size = lbl_Logo.Size;
                pic_Logo.BackColor = lbl_Logo.BackColor;
                pic_Logo.SizeMode = PictureBoxSizeMode.Zoom;
                pic_Logo.Image = Image.FromFile(fileLogo);

                lbl_Logo.Visible = false;
                Controls.Add(pic_Logo);
            }

            if (File.Exists(fileIkon))
            {
                this.Icon = new Icon(fileIkon);
            }

            this.Text = "Data Karyawan";
        }

        private void EstablishConn(string connstring) //Polymorphism
        {
            try
            {
                this.connString = connstring;
                conn = new NpgsqlConnection(connString);

                // Test connection
                conn.Open();
                MessageBox.Show("Connection to PostgreSQL is successful!", "Connection Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to PostgreSQL! Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EstablishConn() //Polymorphism
        {
            MessageBox.Show("Connection to PostgreSQL is success", "Initializing Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            EstablishConn(connString);
            LoadDepartemen();
            LoadData();
        }

        private void LoadDepartemen()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT id_dep, nama_dep FROM departemen";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        comboBox1.DisplayMember = "nama_dep";
                        comboBox1.ValueMember = "id_dep";
                        comboBox1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT * FROM kr_select()";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        dt = new DataTable();
                        adapter.Fill(dt);
                        dgv_karyawan.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Insert_Click(object sender, EventArgs e)
        {
            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();
                sql = "SELECT kr_insert(@nama, @id_dep)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", textBox1.Text);
                cmd.Parameters.AddWithValue("@id_dep", comboBox1.SelectedValue.ToString());

                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data berhasil ditambahkan!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (lbl_KaryawanTerpilih.Text == "")
            {
                MessageBox.Show("Pilih data yang akan diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();
                sql = "SELECT kr_update(@id_karyawan, @nama, @id_dep)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id_karyawan", lbl_KaryawanTerpilih.Text);
                cmd.Parameters.AddWithValue("@nama", textBox1.Text);
                cmd.Parameters.AddWithValue("@id_dep", comboBox1.SelectedValue.ToString());

                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data berhasil diubah!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (lbl_KaryawanTerpilih.Text == "")
            {
                MessageBox.Show("Pilih data yang akan dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        sql = "SELECT kr_delete(@id_karyawan)";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id_karyawan", lbl_KaryawanTerpilih.Text);

                            var result = (int)cmd.ExecuteScalar();
                            if (result == 1)
                            {
                                MessageBox.Show("Data berhasil dihapus!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                lbl_KaryawanTerpilih.Text = "";
                                LoadData();
                            }
                            else
                            {
                                MessageBox.Show("Data gagal dihapus!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_LoadData_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgv_karyawan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv_karyawan.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }

            DataGridViewRow row = dgv_karyawan.Rows[e.RowIndex];
            lbl_KaryawanTerpilih.Text = row.Cells["_id_karyawan"].Value.ToString().Trim();
            textBox1.Text = row.Cells["_nama"].Value.ToString();
            comboBox1.SelectedValue = row.Cells["_id_dep"].Value.ToString();
        }
    }
}
