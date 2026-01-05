using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker_Core
{
    internal class Expense
    {
        public decimal Amount { get; set; }
        public string Category { get; set; }

        public DateTime Date { get; set; }

        public Expense(decimal Amount,string Category,DateTime Date)
        {
            this.Amount = Amount;
            this.Category = Category;
            this.Date = Date;

        }

        public Expense()
        {

        }
    }
}
