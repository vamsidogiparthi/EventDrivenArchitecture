namespace Common.Messaging.Events;
public record PizzaOrderCreatedEvent(Guid OrderId, string CustomerName, DateTime OrderDate,
    string AddressLine1, 
    string? AddressLine2, string City, string State, string Zipcode, 
    int PizzaType, List<(string Name, int Category, int CoveringArea)> Toppings, string SpecialInstructions    
    );