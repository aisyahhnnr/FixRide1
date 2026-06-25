using Microsoft.AspNetCore.Mvc;
using FixRide.Models;
using Newtonsoft.Json;
using System.Text;

namespace FixRide.Controllers
{
    public class BookingController : Controller
    {
        private readonly HttpClient _httpClient;

        public BookingController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://3889-153-60-129-43.ngrok-free.app/");
        }

        public IActionResult Index()
        {
            return View();
        }

        // CREATE BOOKING
        [HttpPost]
        public async Task<IActionResult> Create(Booking booking)
        {
            booking.Status = "Menunggu Konfirmasi";

            var json =
                JsonConvert.SerializeObject(booking);

            var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

            var response = await _httpClient.PostAsync("api/Booking", content);

            var result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                dynamic data = JsonConvert.DeserializeObject(result);

                return RedirectToAction("Success", new
                {
                    id = (int)data.id
                });
            }

            ViewBag.Error = $"ERROR {response.StatusCode} : {result}";

            return View("Index", booking);
        }

       // STATUS BOOKING
       
        [HttpGet]
        public async Task<IActionResult> GetStatus(int id)
        {
            var response =
                await _httpClient.GetAsync($"api/Booking/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return Json(new
                {
                    success = false
                });
            }

            var json =
                await response.Content.ReadAsStringAsync();

            var booking =
                JsonConvert.DeserializeObject<Booking>(json);

            return Json(new
            {
                success = true,
                status = booking.Status,
                nomorAntrean = booking.NomorAntrean
            });
        }

        
        // HALAMAN SUCCESS
      
        public async Task<IActionResult> Success(int id)
        {
            var response =
                await _httpClient.GetAsync($"api/Booking/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var json =
                await response.Content.ReadAsStringAsync();

            var booking =
                JsonConvert.DeserializeObject<Booking>(json);

            return View(booking);
        }
    }
}