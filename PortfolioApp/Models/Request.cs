using System;
using System.ComponentModel.DataAnnotations;

namespace PortfolioApp.Models
{
    public class Request
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime DateSubmitted { get; set; }
    }
}
