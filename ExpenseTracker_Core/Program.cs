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

                
                
                Console.WriteLine("5. Search by category");
                Console.WriteLine("6. Expense By Higher to Low Order");
                Console.WriteLine("7. Total For Catgory");

                Console.WriteLine("8. Exit");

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



                        

                        case 8:

                            Console.WriteLine("Exited Gooodbyyee");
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


                        


                        break;
                        default:
                            Console.WriteLine("error");
                            break;
                    }
            }

        }
    }
}
