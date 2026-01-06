using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker_Core
{
    internal class ExpenseManager
    {
        List<Expense> Expenses = new List<Expense>();
       
        
        public ExpenseManager()
        {
            Expense pre = new Expense(100, "Work", DateTime.Now);
            Expense pre2 = new Expense(600, "Work", DateTime.Now);
            Expense pre1 = new Expense(300, "office supply", DateTime.Now);
            Expenses.Add(pre);
            Expenses.Add(pre1);
            Expenses.Add(pre2);

        }
        public void AddExpense(decimal amount, string category, DateTime date)
        {
            Expense item = new Expense(amount, category, date);
            Expenses.Add(item);


        }

        public List<Expense> ListExpenses()
        {
            return Expenses;
        }

        public void CaculateTotal()
        {
            decimal Total = 0;
            foreach (Expense m in Expenses)
            {
                Total = Total + m.Amount;
            }
            Console.WriteLine($"------------------------- ");
            Console.WriteLine($"Total calculation {Total} ");
            Console.WriteLine($"------------------------- ");
        }

      
        public List<Expense> ByCategory(string cat)
        {

            List<Expense> catgorized = Expenses.Where(m => m.Category == cat).ToList();
            return catgorized;
            
            
                


        }



    }
}
