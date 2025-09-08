
using Clinic.model;
using Clinic.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.Models
{
    public class Doctor
    {
        [DefaultValue(0)]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public string Username { get; set; }
        [Required(ErrorMessage = "Please Enter a Valid Email Address")]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please Enter a Password")]
        [DataType(DataType.Password)]
        public string Specialty { get; set; }
        public string Age { get; set; }
        public string Phone { get; set; }
        public DateTime ResevationDate { get; set; }

        public virtual ICollection<Reservation> Reservations { get; set; }
        public int dept_id { get; set; }
        [ForeignKey("spec_id")]
        public virtual Specialization Specializations { get; set; }



    }
}
