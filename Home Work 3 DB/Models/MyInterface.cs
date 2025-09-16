using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home_Work_3_DB.Models
{
    internal class MyInterface
    {
        public void MyInterfaceLibrary()
        {
            string userInput = "Y";
            while (userInput.ToUpper() == "Y")
            {
                Console.WriteLine(" 1. Add book. \n 2. Show all books.\n 3. Search book of author. \n 4. Update data book.\n 5. Delete book. \n 0. Exit");
                Console.WriteLine("========================================================================");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        MyFunc.AddBook();
                        break;
                    case 2:
                        MyFunc.ShowAllBooks();
                        break;
                    case 3:
                        MyFunc.SearchBookByAuthor();
                        break;
                    case 4:
                        MyFunc.UpdateBook();
                        break;
                    case 5:
                        MyFunc.DeleteBook();
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine("Do you want to continue? (Y/N): ");
                Console.WriteLine("========================================================================");
                userInput = Console.ReadLine();

            }

        }
    }
}
