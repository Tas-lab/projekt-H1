using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace projekt_H1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //while loop for at køre menuen indtil brugeren vælger at afslutte
            // menuen er inden under fordi så kan man gå tilbage til menuen igen.

            // initialisere en liste før menuen for at gemme opgaverne. vigtigt at det er udenfor While loop

            List<string> Tasklist = new List<string>();
            bool running = true;
            while (running)

            {


                string choiceinput;

                //menuen
                Console.WriteLine("    MY Tasklist   1");
                Console.WriteLine("------------------------");
                Console.WriteLine("  1.Add a task  ");
                Console.WriteLine("  2.Remove a task  ");
                Console.WriteLine("  3.Show the tasks  ");
                Console.WriteLine("  4.Mark the tasks  ");
                Console.WriteLine("  5.Exit  ");
                Console.WriteLine("  Choose an option between(1-5):  ");

                choiceinput = Console.ReadLine()!;
                int.TryParse(choiceinput, out int choice);// konverterer input til et heltal

                Console.Clear();


                switch (choice)
                {
                    case 1:
                        //tilføje en opgave
                        AddTask(Tasklist);
                        GettaskCount(Tasklist);
                        break;
                    case 2:
                        // fjern en opgave
                        RemoveTask(Tasklist);
                        GettaskCount(Tasklist);

                        break;
                    case 3:
                        // vis opgaverne
                        Console.WriteLine("Here are your tasks:");
                        ShowThelist(Tasklist);
                        break;
                    case 4:
                        // marker en opgave som færdig
                        Completetask(Tasklist);
                        break;
                    case 5:
                        running = false;// sætter running til false for at afslutte while loop
                        // afslutter programmet
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please choose a number between 1-5.");
                        Console.WriteLine("Press any key to try again");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                }


            }






        }

        // en funktion der tæller hvor mange opgaver der er i liste 
        static int GettaskCount(List<string> Tasklist)
        {
            int count = 0;
            for (int i = 0; i < Tasklist.Count; i++)
            {
                count++;
            }
            return count;
        }

        // en funktion der tilføjer en opgave til listen 
        static void AddTask(List<string> TaskList)
        {

            if (TaskList.Count <= 4)// fordi det er index fra 0-4 der svare til 5 opgaver.
            {
                Console.WriteLine("You can add a Task");
                string newTask = Console.ReadLine()!;
                TaskList.Add(newTask);
                Console.WriteLine($"Task ' {newTask}' has been added to your list.");
                Console.WriteLine("press any key to go back to menu");
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                Console.WriteLine("You can only have 5 task in your list.");
                Console.WriteLine(" Please remove a task before adding a new one.");
                Console.WriteLine("press any key to go back to menu");
                Console.ReadKey();
                Console.Clear();
            }

        }

        // en funktion der fjerner en opgave fra listen
        static void RemoveTask(List<string> TaskList)
        {
            Console.WriteLine("Enter the task number you want to remove:");
            string tasknumber = Console.ReadLine()!;
            int.TryParse(tasknumber, out int taskIndex);

            if (taskIndex >= 0 && taskIndex < TaskList.Count)
            {
                string removedTask = TaskList[taskIndex];
                TaskList.RemoveAt(taskIndex); // fjerner opgaven fra listen ved given index
                Console.WriteLine(taskIndex + " has been removed from your list.");
                Console.WriteLine("press any key to go back to menu");
                Console.ReadKey();
                Console.Clear();

            }
            else
            {
                Console.WriteLine("Invalid task number.Please try again.");
                Console.WriteLine("press any key to go back to menu"); // ikke særlig funktionelt og irrterende at gå tilbage til menu for 
                                                                       // at prøv igen skal se nærmer ssener hen
                Console.ReadKey();
                Console.Clear();
            }

        }


        // funktion for at vise listen
        static void ShowThelist(List<string> TaskList)
        {
            if (TaskList.Count == 0)
            {
                Console.WriteLine("There are no tasks yet");
            }
            else
            {
                for ( int i = 0; i < TaskList.Count ; i++) 
                {
                    Console.WriteLine($"{i + 1}:  {TaskList[i]}"); // det er i +1 fordi vil gerne have listen starter med  og ikke 0. uden +1 1 vil den blot tage index nummeret. 
                }
            }
            Console.WriteLine("press any key to go back to menu");
            Console.ReadKey();
            Console.Clear();
        }


        // funktion for at markere en opgave som færdig

        static void Completetask(List<string> TaskList)
        {

            if (TaskList.Count >= 0)
            {
                Console.WriteLine("Mark a task as completed by entering the task number:");
                string completedTask = Console.ReadLine()!;
                if (int.TryParse(completedTask, out int TaskIndex) && TaskIndex >= 0 && TaskIndex <= TaskList.Count)
                {
                    //Tilføj Mark as [Done] hvis opgave ikke i forvejen er markerede 
                    if (!TaskList[TaskIndex].StartsWith("[Done]"))
                    {
                        TaskList[TaskIndex] = "[Done]" + TaskList[TaskIndex];// tilføjer done til opgaven på listen
                        Console.WriteLine(TaskList[TaskIndex] + " has been marked as completed.");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    else// hvis den er markede done i forevejn så skal man vide at det i forvejen er gjort.
                    {
                        Console.WriteLine("The Task is already completed");
                        Console.WriteLine("press any key to go back to menu");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid task number. Please try again.");
                    Console.WriteLine("press any key to go back to menu");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            else
            {
                Console.WriteLine("no. Please try again.");
                Console.WriteLine("press any key to go back to menu");
                Console.ReadKey();
                Console.Clear();
            }
            
        }
    }
}
