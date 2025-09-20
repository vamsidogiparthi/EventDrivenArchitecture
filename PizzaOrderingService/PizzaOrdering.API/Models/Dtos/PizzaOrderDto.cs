
namespace PizzaOrdering.API.Models.Dtos;

public record PizzaOrderDto(string CustomerName, string AddressLine1, string AddressLine2, 
    string City, string State, string ZipCode, PizzaItem PizzaItem, string SpecialInstructions);

public record PizzaItem(PizzaType PizzaType, PizzaToppings[] PizzaToppings);

public record PizzaToppings(string Name, int Category, CoveringArea CoveringArea);
