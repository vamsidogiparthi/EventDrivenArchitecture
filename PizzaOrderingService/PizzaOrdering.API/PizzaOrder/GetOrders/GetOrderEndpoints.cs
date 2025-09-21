
namespace PizzaOrdering.API.PizzaOrder.GetOrders;

public record GetOrdersResponse(IEnumerable<PizzaOrderDto> Orders);
public class GetOrderEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/pizzaorders", async (ISender sender) =>
        {
            var query = new GetOrdersQuery();
            var result = await sender.Send(query);
            return Results.Ok(new GetOrdersResponse(result.PizzaOrders));
        }).WithName("GetPizzaOrders")
        .WithDescription("Get all pizza orders")
        .Produces<GetOrdersResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
