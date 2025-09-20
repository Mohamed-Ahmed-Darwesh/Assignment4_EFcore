using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_4.Airline_Models
{
    public class Crew
    {
        [Key]
        public int AircraftId { get; set; }
        [Display(Name = "Maj Pilot")]
        [StringLength(60)]
        public string? Maj_pilot { get; set; }

        [StringLength(60)]
        public string? Assistant { get; set; }

        [StringLength(50)]
        public string? Host1 { get; set; }

        [StringLength(50)]
        public string? Host2 { get; set; }

    }
}
