using System;

namespace Assignment_10_ADVC_01;

// Q10: Interface constraint
public interface IRun
{
    void Run();
}

public class TaskJob : IRun
{
    public void Run()
    {
        Console.WriteLine("Task is running.");
    }
}

public class JobRunner<T> where T : IRun
{
    public void Start(T job)
    {
        job.Run();
    }
}
