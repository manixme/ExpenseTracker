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
      
        public List<Expense> ByCategory(string cat)
        {

            List<Expense> catgorized = Expenses.Where(m => m.Category == cat).ToList();
            return catgorized;

        }


        public decimal CaculateTotal()
        {
            return Expenses.Sum(m => m.Amount);
        }

        public List<Expense> OrderByDes()
        {
            return Expenses.OrderByDescending(m => m.Amount).ToList();
        }

        public decimal TotalForCategory(string cate)
        {
            return Expenses.Where(m => m.Category == cate).Sum(m => m.Amount);

        }

       public bool DeleteExpense(int index)
        {
            if (index < 0 || index >= Expenses.Count)
            {
                return false;
            }
            else
            {
                Expenses.RemoveAt(index);
                return true;
            }


        }

        public void LoadFromFile()
        {
            if (!File.Exists("Expenses.txt"))
                return;

            string[] lines = File.ReadAllLines("Expenses.txt");

            Expenses.Clear();

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                decimal amount = decimal.Parse(parts[0]);
                string category = parts[1];
                DateTime date = DateTime.Parse(parts[2]);

                Expenses.Add(new Expense(amount, category, date));
            }
        }

            public void SaveToFile()
        {
            List<string> lines = new List<string>();

            foreach(Expense e in Expenses)
            {
                string line = $"{e.Amount}| {e.Category} | {e.Date}";
                lines.Add(line);
            }
            File.WriteAllLines("expense.txt", lines);
        }







        }


       


    }

