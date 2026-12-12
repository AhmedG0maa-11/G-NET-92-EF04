using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EF_Assignment_04.Enums;

namespace EF_Assignment_04
{
    public class Transaction
    {
        public string TransactionNumber { get; set; } 
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Note { get; set; }

        public string AccountNumber { get; set; } 
        public Account Account { get; set; } 
    }
}
