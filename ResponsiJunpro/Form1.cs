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
            // [API] Hapus tanda // di baris bawah untuk menampilkan tombol "Cek Ongkir"
            // TambahTombolApi();
        }

        // =====================================================================
        // [API] TOMBOL CEK ONGKIR (MODUL 10)  >>> BELUM AKTIF <<<
        // Menambah tombol di kiri bawah form yang membuka FormApi.
        // Cara mengaktifkan: aktifkan Api.cs dan FormApi.cs, hapus /* dan */
        // di bawah, lalu hapus // pada TambahTombolApi() di constructor.
        // =====================================================================
        /*
        private void TambahTombolApi()
        {
            Button btn_Api = new Button();
            btn_Api.Name = "btn_Api";
            btn_Api.Text = "Cek Ongkir";
            btn_Api.Location = new Point(45, 453);   // sejajar tombol Load Data
            btn_Api.Size = new Size(110, 25);
            btn_Api.Click += (s, e) =>
            {
                using (FormApi formApi = new FormApi())
                {
                    formApi.ShowDialog(this);   // buka sebagai jendela dialog
                }
            };
            Controls.Add(btn_Api);
        }
        */

        // =====================================================================
        // GANTI LOGO
        // Cara pakai:
        //   1. Taruh file gambar logo dengan nama "logo.png" di folder ResponsiJunpro/
        //      (satu folder dengan Form1.cs). Format .jpg juga bisa, tinggal ganti
        //      nama file di variabel fileLogo di bawah.
        //   2. (Opsional) Taruh juga "logo.ico" di folder yang sama untuk ikon
        //      jendela (pojok kiri atas) dan ikon file .exe.
        //   3. Build/run ulang. File-nya otomatis ikut ter-copy ke folder output
        //      (sudah diatur di ResponsiJunpro.csproj).
        // Kalau file tidak ditemukan, logo tetap pakai tulisan "LogoKu!" bawaan.
        // =====================================================================
        private void PasangLogo()
        {
            // Lokasi file dicari di folder tempat .exe berjalan (bin/Debug/...)
            string fileLogo = Path.Combine(AppContext.BaseDirectory, "logo.png");
            string fileIkon = Path.Combine(AppContext.BaseDirectory, "logo.ico");

            // --- Gambar logo di kiri atas form ---
            if (File.Exists(fileLogo))
            {
                // Buat PictureBox dengan posisi & ukuran yang sama persis
                // dengan label lbl_Logo, supaya tata letak form tidak berubah
                PictureBox pic_Logo = new PictureBox();
                pic_Logo.Name = "pic_Logo";
                pic_Logo.Location = lbl_Logo.Location;   // posisi sama (20, 42)
                pic_Logo.Size = lbl_Logo.Size;           // ukuran sama (100 x 60)
                pic_Logo.BackColor = lbl_Logo.BackColor; // latar sama (Azure)

                // Zoom = gambar diperbesar/diperkecil supaya muat, tanpa gepeng
                pic_Logo.SizeMode = PictureBoxSizeMode.Zoom;
                pic_Logo.Image = Image.FromFile(fileLogo);

                // Sembunyikan label lama, lalu tampilkan PictureBox penggantinya
                lbl_Logo.Visible = false;
                Controls.Add(pic_Logo);
            }

            // --- Ikon jendela (pojok kiri atas & taskbar) ---
            if (File.Exists(fileIkon))
            {
                this.Icon = new Icon(fileIkon);
            }

            // Judul jendela (sebelumnya "Form1"). Ganti sesuai keinginan.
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
