// =====================================================================
// FORM CEK ONGKIR (MODUL 10 - LAB 10.1)  >>> BELUM AKTIF <<<
//
// Form terpisah supaya tampilan CRUD karyawan di Form1 tidak berubah.
// Komponen dibuat lewat kode (tanpa Designer) supaya cukup satu file.
// Dibuka dari tombol "Cek Ongkir" di Form1 (blok [API] di Form1.cs).
//
// Cara mengaktifkan: aktifkan dulu Api.cs, lalu hapus baris  /*  dan  */
// di file ini.
// =====================================================================
/*
namespace ResponsiJunpro
{
    public class FormApi : Form   // Inheritance, sama seperti Form1
    {
        // Form hanya kenal interface, bukan class Api langsung (abstraksi)
        private readonly IApiService api = new Api();

        private TextBox tbAsal = new TextBox();
        private TextBox tbTujuan = new TextBox();
        private TextBox tbBerat = new TextBox();
        private RadioButton rbPos = new RadioButton();
        private RadioButton rbJne = new RadioButton();
        private RadioButton rbTiki = new RadioButton();
        private Button btnCekHarga = new Button();
        private GroupBox groupBox1 = new GroupBox();
        private Label lblHasil = new Label();

        public FormApi()
        {
            SusunTampilan();
            IsiAutocomplete();
        }

        // Tata letak komponen (meniru tampilan "Cek Harga Ongkir" di modul)
        private void SusunTampilan()
        {
            Text = "Cek Harga Ongkir";
            ClientSize = new Size(640, 300);
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(new Label { Text = "Kota / Kabupaten Asal", Location = new Point(20, 20), AutoSize = true });
            tbAsal.SetBounds(20, 40, 240, 23);
            Controls.Add(tbAsal);

            Controls.Add(new Label { Text = "Kota / Kabupaten Tujuan", Location = new Point(20, 75), AutoSize = true });
            tbTujuan.SetBounds(20, 95, 240, 23);
            Controls.Add(tbTujuan);

            Controls.Add(new Label { Text = "Berat (gram)", Location = new Point(20, 130), AutoSize = true });
            tbBerat.SetBounds(20, 150, 240, 23);
            Controls.Add(tbBerat);

            rbPos.Text = "POS"; rbPos.SetBounds(20, 185, 60, 24);
            rbJne.Text = "JNE"; rbJne.SetBounds(90, 185, 60, 24); rbJne.Checked = true;
            rbTiki.Text = "TIKI"; rbTiki.SetBounds(160, 185, 60, 24);
            Controls.AddRange(new Control[] { rbPos, rbJne, rbTiki });

            btnCekHarga.Text = "Cek Harga Layanan";
            btnCekHarga.SetBounds(20, 225, 240, 30);
            btnCekHarga.Click += btnCekHarga_Click;
            Controls.Add(btnCekHarga);

            groupBox1.Text = "Detail Layanan";
            groupBox1.SetBounds(290, 20, 330, 255);
            lblHasil.SetBounds(10, 25, 310, 220);
            groupBox1.Controls.Add(lblHasil);
            Controls.Add(groupBox1);
        }

        // Ambil daftar nama dari API lalu jadikan autocomplete textbox
        // (catatan: bisa lambat karena request API dilakukan berulang)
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
            // Validasi input (di modul pakai int.Parse yang crash kalau berat kosong)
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
    }
}
*/
