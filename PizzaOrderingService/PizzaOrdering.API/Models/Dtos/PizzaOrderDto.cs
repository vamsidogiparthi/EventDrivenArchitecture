
namespace PizzaOrdering.API.Models.Dtos;

public record PizzaOrderDto(string CustomerName, string AddressLine1, string? AddressLine2, 
    string City, string State, string ZipCode, PizzaItemDto[] PizzaItems, string SpecialInstructions);

public record PizzaItemDto(PizzaType PizzaType, PizzaToppingsDto[] PizzaToppings);

public record PizzaToppingsDto(string Name, int Category, CoveringArea CoveringArea);
