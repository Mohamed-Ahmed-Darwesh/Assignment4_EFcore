using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_4.Airline_Models
{
    [PrimaryKey(nameof(Emp_Id))]
    public class Emp_Qualifications
    {

        
        public int Emp_Id { get; set; }
        public string Qualifications { get; set; } = null!;

    }
}
