

namespace PizzaOrdering.API.PizzaOrder.CreateOrder;

public record CreatePizzaOrderRequest(PizzaOrderDto  PizzaOrder);
public record CreatePizzaOrderResponse(Guid OrderId);
public class CreateOrderEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/pizzaorders", async (CreatePizzaOrderRequest order, ISender sender) =>
        {
            var command = new CreatePizzaOrderCommand(order.PizzaOrder);
            var result = await sender.Send(command);
            return Results.Created("/pizza/ordered", new CreatePizzaOrderResponse(result.OrderId));
        }).WithName("OrderPizza")
        .WithDescription("Order a new pizza")
        .Produces<CreatePizzaOrderResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
