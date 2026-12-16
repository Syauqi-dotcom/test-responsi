// API Cek Ongkir (Modul 10), belum aktif. Butuh RestSharp 106.11.4
/*
using RestSharp;

namespace ResponsiJunpro
{
    public interface IApiService //Abstraksi
    {
        List<string> GetDaftarNama();
        int GetIdByNama(string nama);
        List<string> GetLayanan(int idAsal, int idTujuan, int berat, string kurir);
    }

    public class Api : IApiService
    {
        //Encapsulation
        private const string BaseUrl = "https://ISI-BASE-URL";
        private const string ApiKey = "ISI-API-KEY";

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
                    continue;
                }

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
