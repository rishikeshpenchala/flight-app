using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FlightApp.Models
{
    public class Flight
    {
        public int FlightId { get; set; }   // PK

        [Required(ErrorMessage = "Please enter a flight number.")]
        public string FlightNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a departure city.")]
        public string FromCityId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a destination city.")]
        public string ToCityId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a date.")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Please enter a price.")]
        [Range(1, 100000, ErrorMessage = "Price must be positive.")]
        public decimal? Price { get; set; }

        [ValidateNever]
        public City FromCity { get; set; } = null!;

        [ValidateNever]
        public City ToCity { get; set; } = null!;

        public string Slug =>
            $"{FlightNumber.Replace(" ", "-").ToLower()}-{Date?.ToString("yyyyMMdd")}";
    }
}