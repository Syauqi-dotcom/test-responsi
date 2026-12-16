# Responsi Junior Project

Aplikasi Windows Forms (C#) untuk mengelola data karyawan dan departemen. Database memakai PostgreSQL, dan semua operasi CRUD lewat fungsi yang ada di database (`kr_select`, `kr_insert`, `kr_update`, `kr_delete`).

## Isi repository

```
.
├── ResponsiJunpro.sln
├── ResponsiJunpro/
│   ├── ResponsiJunpro.csproj
│   ├── Program.cs
│   ├── Form1.cs              logika koneksi dan CRUD
│   ├── Form1.Designer.cs     tampilan form
│   ├── Form1.resx
│   ├── Api.cs                akses REST API (Modul 10, masih dikomentari)
│   └── FormApi.cs            form Cek Ongkir (Modul 10, masih dikomentari)
├── database/
│   ├── 01_tabel.sql          tabel departemen, jabatan, karyawan
│   ├── 02_data_departemen.sql
│   └── 03_fungsi.sql         kr_select, kr_insert, kr_update, kr_delete
└── docs/
    ├── database-diagram.drawio  diagram database (sumber, buka di draw.io)
    ├── database-diagram.png     hasil ekspor diagram
    ├── LaporanPengerjaan.pdf
    ├── Worksheet_Responsi.docx
    ├── Worksheet_Responsi.pdf
    └── screenshots/
```

## Database

Buat database `Responsi` di pgAdmin, lalu jalankan file di folder `database/` sesuai urutan nomornya.

Koneksi diatur di `Form1.cs` pada variabel `connString`. Sesuaikan `Password` dengan password PostgreSQL masing-masing.

![Struktur database](docs/database-diagram.png)

| Tabel | Kolom |
|---|---|
| departemen | id_dep (PK), nama_dep |
| jabatan | id_jabatan (PK), nama_jabatan, salary |
| karyawan | id_karyawan (PK, format `K-n`), nama, id_dep (FK), id_jabatan (FK) |

## CRUD

| Tombol | Method di `Form1.cs` | Fungsi PostgreSQL |
|---|---|---|
| Load Data | `LoadData()` | `kr_select()` |
| Insert | `btn_Insert_Click` | `kr_insert(_nama, _id_dep)` |
| Edit | `btn_Edit_Click` | `kr_update(_id_karyawan, _nama, _id_dep)` |
| Delete | `btn_Delete_Click` | `kr_delete(_id_karyawan)` |

Fungsi insert, update, dan delete mengembalikan `1` kalau berhasil dan `0` kalau gagal. Untuk edit dan delete, pilih dulu baris di tabel supaya ID karyawan terisi.

![Form utama](docs/screenshots/form-utama.png)

## Konsep OOP

- Inheritance: `Form1` turunan dari class `Form`.
- Encapsulation: field `conn`, `connString`, `sql`, `cmd`, dan `dt` dibuat `private`.
- Polymorphism: method `EstablishConn` di-overload, satu dengan parameter connection string dan satu tanpa parameter.

## Dokumentasi

Laporan lengkap ada di [docs/LaporanPengerjaan.pdf](docs/LaporanPengerjaan.pdf), worksheet ada di [docs/Worksheet_Responsi.pdf](docs/Worksheet_Responsi.pdf). Screenshot tiap fitur (koneksi, insert, edit, delete) ada di `docs/screenshots/`.
