using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_4.Airline_Models
{
    public class Airline
    {
        public int Id { get; set; }
        [StringLength(120)]
        public string? Name { get; set; }
        public string? Address { get; set; }
        [Display(Name = "Contact Person")]
        public string? Cont_person { get; set; }

        [InverseProperty(nameof(Employee.Airline))]
        public ICollection<Employee>? Employees { get; set; } = new HashSet<Employee>();


        [InverseProperty(nameof(Transaction.Airline))]
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();

        [InverseProperty(nameof(Airline_Phones.Airline))]
        public ICollection<Airline_Phones> Phones { get; set; } = new HashSet<Airline_Phones>();

        public ICollection<Aircraft> Aircrafts { get; set; } = new HashSet<Aircraft>();
        
    }
}
