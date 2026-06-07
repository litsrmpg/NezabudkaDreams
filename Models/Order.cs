using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NezabudkaDreams.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Display(Name = "Дата заказа")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Display(Name = "Статус")]
        public string Status { get; set; } = "Новый";

        [Required(ErrorMessage = "Адрес доставки обязателен")]
        [Display(Name = "Адрес доставки")]
        public string DeliveryAddress { get; set; }

        [Display(Name = "Сумма")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public string? UserId { get; set; }

        [Display(Name = "Пользователь")]
        public ApplicationUser? User { get; set; }


        [Display(Name = "ФИО заказчика")]
        public string? CustomerName { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    }
}