using System;
using System.ComponentModel.DataAnnotations;

namespace NezabudkaDreams.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Display(Name = "Текст отзыва")]
        public string Comment { get; set; }

        [Display(Name = "Оценка")]
        [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
        public int Rating { get; set; }

        public DateTime Date { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
