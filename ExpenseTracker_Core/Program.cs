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
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("welcome to Expense Manager");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Add Expenses");
                Console.WriteLine("2. List Expenses");
                
                Console.WriteLine("3. Show Total expenses");

                Console.WriteLine("4  Delete Expense");
                
                Console.WriteLine("5. Search by category");
                Console.WriteLine("6. Expense By Higher to Low Order");
                Console.WriteLine("7. Total For Catgory");

                Console.WriteLine("8. Exit");
                Console.ResetColor();

                string Choice = Console.ReadLine();
                int e;
                bool i = int.TryParse( Choice , out e);

                if(i == false)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: Invalid input");
                    Console.ResetColor();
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
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error: Invalid input");
                            Console.ResetColor();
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



                        

                        case 8:
                        Manager.SaveToFile();

                            Console.WriteLine(" Data saved And Exited Gooodbyyee");
                            return;
                        case 3:
                            decimal total = Manager.CaculateTotal();
                        Console.WriteLine($"------------------------- ");
                        Console.WriteLine($"Total calculation {total} ");
                        Console.WriteLine($"------------------------- ");
                        break;

                    case 5:
                        Console.WriteLine("Enter the Category");
                        string cat = Console.ReadLine();


                        List<Expense> Catgoryexpense = Manager.ByCategory(cat);
                        if (!Catgoryexpense.Any())
                        {
                            Console.WriteLine("----------------------");
                            Console.WriteLine("No such Expenses Found");
                            Console.WriteLine("-----------------------");
                        }
                        else
                        {
                            foreach (Expense m in Catgoryexpense)
                            {
                                Console.WriteLine("--------------------");
                                Console.WriteLine($"Amount = {m.Amount}");
                                Console.WriteLine($"Category = {m.Category}");
                                Console.WriteLine($"Date = {m.Date}");
                                Console.WriteLine("--------------------");
                            }
                        }

                    


                        break;

                    case 6:
                        List<Expense> order = Manager.OrderByDes();
                    foreach(Expense m in order)
                        {
                            Console.WriteLine("--------------------");
                            Console.WriteLine($"Amount = {m.Amount}");
                            Console.WriteLine($"Category = {m.Category}");
                            Console.WriteLine($"Date = {m.Date}");
                            Console.WriteLine("--------------------");
                        }




                        break;


                    case 7:
                        Console.WriteLine("Enter The Category to Total");
                        string j = Console.ReadLine();
                        decimal totalforcat = Manager.TotalForCategory(j);
                        Console.WriteLine($"Total of category {j}");
                        Console.WriteLine($" === ==  ==== === === == = == = = == =  {totalforcat}");
                        break;
                    case 4:
                        List<Expense> jog = Manager.ListExpenses();
                        int index = 1;
                        foreach (Expense m in jog)
                        {
                            Console.WriteLine($"{index}. {m.Category} Amount = {m.Amount} Date ===== {m.Date}");
                            index = index + 1;
                        }
                        Console.WriteLine("Enter Index to delete");
                        string inputdelete = Console.ReadLine();
                        int delete;
                        bool val = int.TryParse(inputdelete , out delete);
                        if (val == false)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error: Invalid input");
                            Console.ResetColor();
                            break;
                        }

                        int actualIndex = delete - 1;
                        bool result = Manager.DeleteExpense(actualIndex);

                        if (result)
                        {
                            Console.WriteLine("Expense Deleted");
                        }
                        else
                        {
                            Console.WriteLine("No expenses Found eroor");
                        }


                            break;
                        default:
                            Console.WriteLine("error");
                            break;
                    }
            }

        }
    }
}
