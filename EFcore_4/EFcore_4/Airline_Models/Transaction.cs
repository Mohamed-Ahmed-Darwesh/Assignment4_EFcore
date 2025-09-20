using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_4.Airline_Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue)]
        public double Amount { get; set; }

        public DateTime Date { get; set; }
        [ForeignKey(nameof(Airline))]
        public int AL_Id { get; set; }
        [InverseProperty(nameof(Airline.Transactions))]
        public Airline Airline { get; set; } = null!;
    }
}
