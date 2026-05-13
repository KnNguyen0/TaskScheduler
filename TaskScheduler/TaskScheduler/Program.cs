using System;

class Program
{
    static void Main()
    {
        try
        {
            CreateLogonTask();
            CreateUnlockTask();
            Console.WriteLine("Task creation attempted.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex.Message);
        }
    }

    static void CreateLogonTask()
    {
        Console.WriteLine("Creating Logon Task...");

        Type tsType = Type.GetTypeFromProgID("Schedule.Service");
        dynamic service = Activator.CreateInstance(tsType);
        service.Connect();

        dynamic root = service.GetFolder("\\");

        dynamic task = service.NewTask(0);
        task.RegistrationInfo.Description = "Runs at user logon";

        // Logon trigger
        dynamic trigger = task.Triggers.Create(9); // TASK_TRIGGER_LOGON = 9

        // Action
        dynamic action = task.Actions.Create(0); // TASK_ACTION_EXEC
        action.Path = @"C:\Windows\System32\notepad.exe";

        root.RegisterTaskDefinition(
            "RunOnUserLogon",
            task,
            6,          // TASK_CREATE_OR_UPDATE
            "SYSTEM",
            null,
            5,          // TASK_LOGON_SERVICE_ACCOUNT
            null
        );

        Console.WriteLine("Logon Task created.");
    }

    static void CreateUnlockTask()
    {
        Console.WriteLine("Creating Unlock Task...");

        Type tsType = Type.GetTypeFromProgID("Schedule.Service");
        dynamic service = Activator.CreateInstance(tsType);
        service.Connect();

        dynamic root = service.GetFolder("\\");

        dynamic task = service.NewTask(0);
        task.RegistrationInfo.Description = "Runs on workstation unlock";

        // REAL unlock trigger
        dynamic trigger = task.Triggers.Create(11); // TASK_TRIGGER_SESSION_STATE_CHANGE
        trigger.StateChange = 8;                    // TASK_SESSION_UNLOCK

        // Action
        dynamic action = task.Actions.Create(0); // TASK_ACTION_EXEC
        action.Path = @"C:\Windows\System32\notepad.exe";

        root.RegisterTaskDefinition(
            "RunOnWorkstationUnlock",
            task,
            6,          // TASK_CREATE_OR_UPDATE
            "SYSTEM",
            null,
            5,          // TASK_LOGON_SERVICE_ACCOUNT
            null
        );

        Console.WriteLine("Unlock Task created.");
    }
}
