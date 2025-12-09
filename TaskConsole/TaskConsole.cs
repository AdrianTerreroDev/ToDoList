using ToDoListLibrary;
using System;
using System.Runtime.InteropServices;
List<TaskCreation> taskList = new List<TaskCreation>();

System.Console.WriteLine("1.Add to list 2.Remove from list 3.Mark task complete 4.View list 0. Quit program");
int choiceOption = Convert.ToInt32(Console.ReadLine());

//MENU: Options are 1-4 or anything else to quit.
while(choiceOption != 0){
 int listCount = 0;
 int manageOption = 0;
switch (choiceOption)
{
    case 1: //Add to list
    System.Console.WriteLine("Which task would you like to add to the list?");
    string? taskName;
    
    taskName = Console.ReadLine();
if(!String.IsNullOrEmpty(taskName)){
    TaskCreation newTask = new TaskCreation(taskName, false);
    taskList.Add(newTask);
    System.Console.WriteLine("New List: ");
    foreach (var i in taskList)
        {
            listCount += 1;
            Console.Write(listCount + ". ");
            i.TaskStatus();
        }
}
            else
            {
                System.Console.WriteLine("error. Task has invalid");
            }
            break;
    case 2: //remove from list
    if(taskList.Count == 0)
            {
                System.Console.WriteLine("Your list is empty!");
            }
   foreach (var i in taskList)
        {
            listCount += 1;
            Console.Write(listCount + ". ");
            i.TaskStatus();
        }
        System.Console.WriteLine("Which task number would you like removed?");
        manageOption = Convert.ToInt32(Console.ReadLine());
        if(manageOption > 0 && manageOption <= taskList.Count)
            {
                System.Console.WriteLine("Removing task: " + taskList[manageOption - 1].Name);
                taskList.RemoveAt(manageOption - 1);
            }
            else
            {
                System.Console.WriteLine("Invalid task number.");
            }
    break;

    case 3: // mark complete
        if(taskList.Count == 0)
            {
                System.Console.WriteLine("Your list is empty!");
            }
     foreach (var i in taskList)
        {
            listCount += 1;
            Console.Write(listCount + ". ");
            i.TaskStatus();
        }
        System.Console.WriteLine("Which task number would you like marked complete?");
        manageOption = Convert.ToInt32(Console.ReadLine());
        if(manageOption > 0 && manageOption <= taskList.Count)
            {
               taskList[manageOption - 1].TaskComplete();
            }
            else
            {
                System.Console.WriteLine("Invalid task number.");
            }   break;

    case 4: //view list
     foreach (var i in taskList)
        {
            i.TaskStatus();
        }
    break;

    default: // anything else (or quit)
    System.Console.WriteLine("This program has been terminated.");
    break;
}
System.Console.WriteLine("1.Add to list 2.Remove from list 3.Mark task complete 4.View list 0. Quit program");
choiceOption = Convert.ToInt32(Console.ReadLine());
}
