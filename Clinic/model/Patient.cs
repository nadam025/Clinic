using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using Clinic.Models;
using System.ComponentModel.DataAnnotations.Schema;
using Clinic.model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Clinic.Models
{
    public enum Gender
    {
        female, male
    }
    public class Patient
    {
        [DefaultValue(0)]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public Gender? Gender { get; set; }

        public string PatientName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        [Required(ErrorMessage = "Please Enter a Valid Email Address")]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }
        public string Diseases { get; set; }
        public string Phone { get; set; }
        [Required(ErrorMessage = "Please Enter a Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public int ContactUsID { get; set; }
        public DateTime ResevationDate { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; }

        public int SpecializateCode { get; set; }
        [ForeignKey("SpecializateCode")]
        public virtual Specialization Specialization { get; set; }

    }
}
