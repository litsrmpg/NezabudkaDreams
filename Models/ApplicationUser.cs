using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace NezabudkaDreams.Models
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        [Required(ErrorMessage = "ФИО обязательно")]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        [PersonalData]
        [Display(Name = "Адрес доставки")]
        public string Address { get; set; }

        [PersonalData]
        [Display(Name = "Любимый цветок")]
        public FavoriteFlowerEnum? FavoriteFlower { get; set; }
    }
}
