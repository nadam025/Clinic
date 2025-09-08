using Clinic.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.Models
{
    public class Admin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AdminID { get; set; }
        public string Name_Admin { get; set; }
        public string Phone_Admin { get; set; }
        public string Email_Admin { get; set; }
        public string Password_Admin { get; set; }
        public int DoctorID { get; set; }



    }
}
