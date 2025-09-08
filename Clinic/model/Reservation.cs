using Clinic.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.Models
{
    public class Reservation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReservationID { get; set; }
        public int DoctorID { get; set; }

        public int PatientID { get; set; }
        public int PAYMENTID { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patiant { get; set; }
        public virtual Payment Payment { get; set; }
    }
}
