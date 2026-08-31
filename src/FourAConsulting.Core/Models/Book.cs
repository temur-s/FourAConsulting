using System;
using System.ComponentModel.DataAnnotations;

namespace FourAConsulting.Core.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [Display(Name = "Author")]
        public string Author { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Publish Year")]
        public int PublishYear { get; set; } = DateTime.Now.Year;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Table of Contents (XML / HTML)")]
        public string? TableOfContents { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
