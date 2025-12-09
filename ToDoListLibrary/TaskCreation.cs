
namespace ToDoListLibrary;

//this class will store tasks
//they will have names and be marked completed or uncompleted
//tasks can be added + removed + marked completed + list view
public class TaskCreation
{
    //task name
     public string Name {get; set;}
    public bool IsDone {get; set;}

//constructor
public TaskCreation(string name = "default", bool isDone = false){
        this.Name = name;
        this.IsDone = isDone;
    }

    public void TaskComplete(){
        IsDone = true;
        Console.WriteLine("Task: " + Name + " has been completed.");
    }
public void TaskStatus()
    {
        if(IsDone == true)
        {
            System.Console.WriteLine(Name + " [✔]");
        }
        else
        {
            System.Console.WriteLine(Name + " []");
        }
    }
}