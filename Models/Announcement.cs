using System;
using System.ComponentModel.DataAnnotations;

namespace AyselUniversitesi.Models
{
    public class Announcement
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
    }
}
