using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_4.Airline_Models
{

    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80, MinimumLength = 2)]
        public string? Name { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        public string? Gender { get; set; }

        [StringLength(60)]
        public string? Position { get; set; }

        [Range(1950, 2010)]
        public int BD_Year { get; set; }

        [Range(1, 12)]
        public int BD_Month { get; set; }

        [Range(1, 31)]
        public int BD_Day { get; set; }

        [NotMapped] 
        public int Age 
        { 
            get 
            {
                var today = DateTime.Today;
                var birthDate = new DateTime(BD_Year, BD_Month, BD_Day);
                var age = today.Year - birthDate.Year;
                if (birthDate > today.AddYears(-age)) age--;
                return age;
            }
        }

        [ForeignKey(nameof(Airline))]
        public int AL_Id { get; set; }
        [InverseProperty(nameof(Airline.Employees))]
        public Airline Airline { get; set; } = null!;
        public ICollection<Emp_Qualifications> Emp_Qualifications { get; set; } = new HashSet<Emp_Qualifications>();
    }
}
