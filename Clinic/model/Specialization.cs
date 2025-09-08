
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Clinic.Models;
using Clinic.model;

namespace Clinic.model
{
    public class Specialization
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column(Order = 1)]
        public int Code { get; set; }
        [Required]
        [DisplayName("Specialization Name")]
        public string spec_Name { get; set; }
        [Display(Name = "Image")]
        [DefaultValue("default.png")]
        public string specialize_Pic { get; set; }

        [Required]
        [DisplayName("Doctor Name")]
        public string spec_DoctorName { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }
        public virtual ICollection<Patient> Patients { get; set; }
    }
}
