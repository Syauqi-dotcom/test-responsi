// =====================================================================
// API (MODUL 10 - LAB 10.1)  >>> BELUM AKTIF <<<
//
// Semua kode di file ini sengaja dikomentari supaya tidak ikut
// di-compile / dijalankan dulu.
//
// Cara mengaktifkan:
//   1. Aktifkan PackageReference RestSharp 106.11.4 di ResponsiJunpro.csproj
//      (WAJIB versi 106: SimpleJson / JsonObject / JsonArray hanya ada di sana)
//   2. Isi BaseUrl, ApiKey, dan path ENDPOINT-... di bawah sesuai yang diberikan
//   3. Sesuaikan nama field JSON ("name", "id", "cost", dst.) dengan respons API
//   4. Hapus baris pembuka  /*  dan penutup  */  di file ini
//   5. Aktifkan juga FormApi.cs dan blok [API] di Form1.cs
// =====================================================================
/*
using RestSharp;

namespace ResponsiJunpro
{
    // -----------------------------------------------------------------
    // ABSTRAKSI: interface hanya berisi "apa" yang bisa dilakukan,
    // tanpa "bagaimana". Form cukup kenal IApiService, tidak perlu tahu
    // detail HTTP. Kalau API diganti, cukup buat class baru yang
    // mengimplementasikan interface ini.
    // -----------------------------------------------------------------
    public interface IApiService
    {
        List<string> GetDaftarNama();
        int GetIdByNama(string nama);
        List<string> GetLayanan(int idAsal, int idTujuan, int berat, string kurir);
    }

    // Implementasi IApiService memakai RestSharp (pola sama dengan class Ongkir di modul)
    public class Api : IApiService
    {
        // Encapsulation: URL dan key hanya bisa diakses dari dalam class ini
        private const string BaseUrl = "https://ISI-BASE-URL";   // contoh modul: https://shippingking.hilmo.dev
        private const string ApiKey = "ISI-API-KEY";

        // -------------------------------------------------------------
        // GET daftar nama (untuk autocomplete textbox)
        // Contoh modul: GET {BaseUrl}/api/v1/destination/city/{provinceId}
        //               diulang untuk provinsi 1 s.d. 34
        // -------------------------------------------------------------
        public List<string> GetDaftarNama()
        {
            List<string> hasil = new List<string>();

            for (int id = 1; id <= 34; id++)
            {
                var client = new RestClient($"{BaseUrl}/api/v1/ENDPOINT-DAFTAR/{id}");
                var request = new RestRequest(Method.GET);
                request.AddHeader("key", ApiKey);

                IRestResponse response = client.Execute(request);
                if (!response.IsSuccessful)
                {
                    Console.WriteLine($"Gagal mengambil data {id}: {response.ErrorMessage}");
                    continue;   // lanjut ke id berikutnya
                }

                // Respons berbentuk { "data": [ { "name": ... }, ... ] }
                JsonObject obj = (JsonObject)SimpleJson.DeserializeObject(response.Content);
                JsonArray data = (JsonArray)obj["data"];

                foreach (JsonObject item in data)
                {
                    string nama = (string)item["name"];
                    if (!string.IsNullOrEmpty(nama))
                    {
                        hasil.Add(nama);
                    }
                }
            }

            return hasil;
        }

        // -------------------------------------------------------------
        // GET id berdasarkan nama. Mengembalikan -1 kalau tidak ketemu.
        // Contoh modul: GET {BaseUrl}/api/v1/destination/domestic-destination
        //               ?search={kota}&limit=999&offset=999
        // -------------------------------------------------------------
        public int GetIdByNama(string nama)
        {
            int idHasil = -1;

            var client = new RestClient(
                $"{BaseUrl}/api/v1/ENDPOINT-CARI?search={Uri.EscapeDataString(nama)}&limit=999&offset=999");
            var request = new RestRequest(Method.GET);
            request.AddHeader("key", ApiKey);

            IRestResponse response = client.Execute(request);
            if (!response.IsSuccessful)
            {
                Console.WriteLine("Error: " + response.ErrorMessage);
                return idHasil;
            }

            JsonObject obj = (JsonObject)SimpleJson.DeserializeObject(response.Content);
            JsonArray data = (JsonArray)obj["data"];

            foreach (JsonObject item in data)
            {
                string namaItem = (string)item["city_name"];
                if (string.Equals(namaItem, nama, StringComparison.OrdinalIgnoreCase))
                {
                    idHasil = Convert.ToInt32(item["id"]);
                    break;
                }
            }

            return idHasil;
        }

        // -------------------------------------------------------------
        // POST hitung layanan (form-urlencoded)
        // Contoh modul: POST {BaseUrl}/api/v1/calculate/domestic-cost
        //               origin, destination, weight, courier, price=lowest
        // -------------------------------------------------------------
        public List<string> GetLayanan(int idAsal, int idTujuan, int berat, string kurir)
        {
            List<string> hasil = new List<string>();

            var client = new RestClient($"{BaseUrl}/api/v1/ENDPOINT-HITUNG");
            var request = new RestRequest(Method.POST);
            request.AddHeader("key", ApiKey);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");

            request.AddParameter("origin", idAsal.ToString());
            request.AddParameter("destination", idTujuan.ToString());
            request.AddParameter("weight", berat.ToString());
            request.AddParameter("courier", kurir);
            request.AddParameter("price", "lowest");

            IRestResponse response = client.Execute(request);
            if (!response.IsSuccessful)
            {
                hasil.Add("Error: " + response.ErrorMessage);
                return hasil;
            }

            JsonObject obj = (JsonObject)SimpleJson.DeserializeObject(response.Content);
            JsonArray data = (JsonArray)obj["data"];

            foreach (JsonObject service in data)
            {
                string nama = (string)service["name"];
                string layanan = (string)service["service"];
                string desc = (string)service["description"];
                double cost = Convert.ToDouble(service["cost"]);
                string etd = (string)service["etd"];

                hasil.Add($"{nama} - {layanan} ({desc}) : Rp {cost} - Estimasi {etd} hari");
            }

            return hasil;
        }
    }
}
*/
