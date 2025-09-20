using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_4.Airline_Models
{
    [PrimaryKey(nameof(AL_Id), nameof(Phone))]
    public class Airline_Phones
    {
        [ForeignKey(nameof(Airline))]
        public int AL_Id { get; set; }
        [InverseProperty(nameof(Airline.Phones))]
        public Airline Airline { get; set; } = null!;

        [Phone]
        public string? Phone { get; set; }
    }
}
