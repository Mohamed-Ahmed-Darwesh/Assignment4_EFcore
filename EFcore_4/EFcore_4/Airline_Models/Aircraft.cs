using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_4.Airline_Models
{

    public class Aircraft
    {
        public int Id { get; set; }

        [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000.")]
        public int Capacity { get; set; }

        [Required]
        [StringLength(80)]
        public string? Model { get; set; }

        public Crew Crew { get; set; } = null!;
        public int AL_Id { get; set; }
        public Airline Airline { get; set; } = null!;
        public ICollection<Aircraft_Routes> Aircraft_Routes { get; set; } = new HashSet<Aircraft_Routes>();
    }
}
