using System;
using System.ComponentModel.DataAnnotations;

namespace Fixride.API.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public string NamaCustomer { get; set; }

        public string NoHp { get; set; }

        public string JenisMotor { get; set; }

        public string Layanan { get; set; }

        public string Keluhan { get; set; }

        public DateTime TanggalBooking { get; set; }

        public string Status { get; set; }
        public string? NomorAntrean { get; set; }
    }
}

