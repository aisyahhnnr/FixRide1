using Fixride.API.Data;
using Fixride.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Fixride.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET Semua Booking

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Bookings.ToList());
        }

        // GET Booking berdasarkan ID

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var booking = _context.Bookings.Find(id);

            if (booking == null)
                return NotFound();

            return Ok(booking);
        }

        // POST Booking Baru

        [HttpPost]
        public IActionResult Create(Booking booking)
        {
            booking.Status = "Menunggu Konfirmasi";

            booking.NomorAntrean = null;

            _context.Bookings.Add(booking);

            _context.SaveChanges();

            return Ok(new
            {
                message = "Booking berhasil",
                booking.Id
            });
        }

        // UPDATE Booking
        [HttpPut("{id}")]
        public IActionResult Update(int id, Booking data)
        {
            var booking = _context.Bookings.Find(id);

            if (booking == null)
                return NotFound();

            booking.NamaCustomer = data.NamaCustomer;
            booking.NoHp = data.NoHp;
            booking.JenisMotor = data.JenisMotor;
            booking.Layanan = data.Layanan;
            booking.Keluhan = data.Keluhan;
            booking.TanggalBooking = data.TanggalBooking;

            _context.SaveChanges();

            return Ok(booking);
        }

        // DELETE Booking

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var booking = _context.Bookings.Find(id);

            if (booking == null)
                return NotFound();

            _context.Bookings.Remove(booking);

            _context.SaveChanges();

            return Ok(new
            {
                message = "Booking berhasil dihapus"
            });
        }
    }
}