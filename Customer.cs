using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EF_Assignment_04.Enums;

namespace EF_Assignment_04
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } 
        public string NationalId { get; set; } 
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } 
        public string PhoneNumber { get; set; } 
        public string Address { get; set; } 
        public CustomerType CustomerType { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();
    }
}
