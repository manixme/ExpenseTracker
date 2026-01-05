using ExpenseTracker_Core;

namespace ExpenseTrackerr_Core
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExpenseManager Manager = new ExpenseManager();
            while (true)
            {
                Console.WriteLine("welcome to Expense Manager");
                Console.WriteLine("1. Add Expenses");
                Console.WriteLine("2. List Expenses");
                
                Console.WriteLine("3. Show Total expenses");
                
                Console.WriteLine("4. Exit");



                string Choice = Console.ReadLine();
                int e;
                bool i = int.TryParse( Choice , out e);

                if(i == false)
                {
                    Console.WriteLine("Pls Enter a number");
                    continue;

                }





                switch (e)
                    {
                        case 1:
                            Console.WriteLine("Enter Expense Amount");
                            
                            string  InputAmount = Console.ReadLine();
                            decimal Amount;
                            bool jj = decimal.TryParse(InputAmount, out Amount);
                            if(jj == false)
                            {
                            Console.WriteLine("Pls Enter a number");
                            break;
                            }


                            Console.WriteLine("Enter Expense Category");
                            string Category = Console.ReadLine();
                            Manager.AddExpense(Amount, Category, DateTime.Now);
                            break;
                        case 2:
                    
                        List<Expense> expenses = Manager.ListExpenses();

                        foreach (Expense m in expenses)
                        {
                            Console.WriteLine("--------------------");
                            Console.WriteLine($"Amount = {m.Amount}");
                            Console.WriteLine($"Category = {m.Category}");
                            Console.WriteLine($"Date = {m.Date}");
                            Console.WriteLine("--------------------");
                        }
                        break;



                        

                        case 4:

                            Console.WriteLine("Exited Gooodbyyee");
                            return;
                        case 3:
                            Manager.CaculateTotal();
                            break;
                    
                        default:
                            Console.WriteLine("error");
                            break;
                    }
            }

        }
    }
}
