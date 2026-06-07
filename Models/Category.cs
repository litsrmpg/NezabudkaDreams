using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NezabudkaDreams.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название категории обязательно")]
        [Display(Name = "Название категории")]
        public string Name { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}