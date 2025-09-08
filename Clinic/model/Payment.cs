using Clinic.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.Models
{
    public enum method
    {
        cash, vesa, vodafonecash
    }
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PAYMENTID { get; set; }

        public string First_Name { get; set; }
        public string PriceSurname { get; set; }
        public DateTime? MM_YY { get; set; }
        public int PaymCard_Numberanage { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; }

    }
}
