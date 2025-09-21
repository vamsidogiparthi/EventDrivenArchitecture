namespace Common.Messaging.Events;

public record PizzaOrderCreatedEvent(
    Guid OrderId,
    string CustomerName,
    DateTime OrderDate,
    string AddressLine1,
    string? AddressLine2,
    string City,
    string State,
    string Zipcode,
    List<PizzaItemEvent> PizzaItems,
    string SpecialInstructions
);

public record PizzaItemEvent(
    int PizzaType,
    List<(string Name, int Category, int CoveringArea)> Toppings
);