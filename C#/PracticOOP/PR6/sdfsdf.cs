using System;
using System.Threading;



Thread thread = new Thread(SV);

thread.Name = "SS_chmo";
System.Console.WriteLine($"Name: {thread.Name}");
System.Console.WriteLine($"Priority: {thread.Priority}");
System.Console.WriteLine($"IsAlive: {thread.IsAlive}");
System.Console.WriteLine($"IsBackground: {thread.IsBackground}");
System.Console.WriteLine($"ManagedThreadId: {thread.ManagedThreadId}");



System.Console.WriteLine("Before Sleep");

Thread.Sleep(6000);

thread.Start();

System.Console.WriteLine($"Name: {thread.Name}");
System.Console.WriteLine($"Priority: {thread.Priority}");
System.Console.WriteLine($"IsAlive: {thread.IsAlive}");
System.Console.WriteLine($"IsBackground: {thread.IsBackground}");
System.Console.WriteLine($"ManagedThreadId: {thread.ManagedThreadId}");

void SV()
{
    for (int i = 0; i < 67; i++)
    {
        System.Console.WriteLine($"67 {i}");
    }
}