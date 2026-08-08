using Doccure.WebUI.Dtos.MedicineDtos;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace Doccure.WebUI.Services.MedicineServices
{
    public class MedicineService : IMedicineService
    {
        private readonly HttpClient _httpClient;

        public MedicineService(HttpClient httpClient)
        {
            _httpClient = httpClient;        }

        public async Task CreateMedicineAsync(CreateMedicineDto dto)
        {
            var jsonData = JsonConvert.SerializeObject(dto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await _httpClient.PostAsync("https://localhost:7022/api/Medicines", stringContent);
        }

        public async Task DeleteMedicineAsync(string id)
        {
            var responseMessage = await _httpClient.DeleteAsync($"https://localhost:7022/api/Medicines?id={id}");
        }

        public async Task<List<ResultMedicineDto>> GetAllMedicineAsync()
        {
            var responseMessage = await _httpClient.GetAsync("https://localhost:7022/api/Medicines");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultMedicineDto>>(jsonData);
            return values;
        }

        public async Task<GetByIdMedicineDto> GetByIdMedicineAsync(string id)
        {
            var responseMessage = await _httpClient.GetAsync($"https://localhost:7022/api/Medicines/GetMedicine?id={id}");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<GetByIdMedicineDto>(jsonData);

            return values;
        }

        public async Task UpdateMedicineAsync(UpdateMedicineDto dto)
        {

            var jsonData = JsonConvert.SerializeObject(dto);

            StringContent stringContent =
                new StringContent(jsonData, Encoding.UTF8, "application/json");

            var responseMessage = await _httpClient.PutAsync(
                "https://localhost:7022/api/Medicines",
                stringContent);
        }
    }
}
