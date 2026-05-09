using System;

class Program
{
    static void Main(string[] args)
    {
        // Create order object
        Order order = new Order
        {
            OrderId = 101,
            CustomerName = "Akram",
            Amount = 2500
        };

        // Create processor
        OrderProcessor processor = new OrderProcessor();

        // Create services
        EmailService emailService = new EmailService();
        SMSService smsService = new SMSService();
        LoggerService loggerService = new LoggerService();

        // Subscribe methods to event
        processor.OnOrderPlaced += emailService.SendEmail;
        processor.OnOrderPlaced += smsService.SendSMS;
        processor.OnOrderPlaced += loggerService.LogOrder;

        // Process order
        processor.ProcessOrder(order);

        // Unsubscribe SMS Service (Bonus)
        processor.OnOrderPlaced -= smsService.SendSMS;

        Console.WriteLine("\nAfter Unsubscribing SMS Service:\n");

        // Process another order
        processor.ProcessOrder(order);

        Console.ReadLine();
    }
}
