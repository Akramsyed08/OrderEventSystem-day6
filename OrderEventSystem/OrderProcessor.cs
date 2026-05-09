using System;
using System.Collections.Generic;
using System.Text;

using System;

// Delegate
public delegate void OrderPlacedHandler(Order order);

public class OrderProcessor
{
    // Event
    public event OrderPlacedHandler OnOrderPlaced;

    // Process Order Method
    public void ProcessOrder(Order order)
    {
        Console.WriteLine($"Order Placed: {order.OrderId}");

        // Null-safe event invocation
        OnOrderPlaced?.Invoke(order);
    }
}