using Demo_Solid_Principles_CSharp;
using System;
class Program
{
    static void Main(string[] args)
    {
        //NotificationService Service = new NotificationService();
        //Service.send("hello", "hello this is a test mail");

        Console.WriteLine("After Implementing Solid Principles ,Here we are");
        INotifier notifier = new EmailNotifier();
        
        // here we are depending on Interface not the Concrete class

        NotificationProcessor processor =new NotificationProcessor(notifier);
        processor.Process("welcome to the Application App based on Solid principles");
        notifier = new SMSNotifier();

        NotificationProcessor notificationProcessor =new NotificationProcessor(notifier);
        notificationProcessor.Process("Welcome to the Application based on Solid Principles");
        
    }
}
public class NotificationService
{
    public void send(string type , string message) {

        if (type.ToLower() == "email")
        {
            Console.WriteLine("Sending Email: "+ message);
        }
        else if(type.ToLower() == "sms")
        {
            Console.WriteLine("Sending Sms: "+ message);
        }
    }
}
// Here SRP is voilated :- Sending Mail , Sms are in one  class
// OCP voilated :- (New Logic Break Old Code)
// NO abstraction: - Dip is voilated

