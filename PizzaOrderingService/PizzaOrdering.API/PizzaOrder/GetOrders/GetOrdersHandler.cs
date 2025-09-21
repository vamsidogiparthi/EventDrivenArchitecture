
namespace PizzaOrdering.API.PizzaOrder.GetOrders;

public record GetOrdersQuery() : IRequest<GetOrdersResult>;
public record GetOrdersResult(IEnumerable<PizzaOrderDto> PizzaOrders);
public class GetOrdersHandler(IQuerySession db) : IRequestHandler<GetOrdersQuery, GetOrdersResult>
{
    public async Task<GetOrdersResult> Handle(GetOrdersQuery query, CancellationToken cancellationToken)
    {
        var orders = await db.Query<Models.PizzaOrder>().ToListAsync(cancellationToken);

        var orderDtos = orders.Select(order => new PizzaOrderDto(
            order.CustomerName,
            order.OrderDeliverAddress.AddressLine1,
            order.OrderDeliverAddress.AddressLine2,
            order.OrderDeliverAddress.City,
            order.OrderDeliverAddress.State,
            order.OrderDeliverAddress.ZipCode,
            [.. order.PizzaItems.Select(item => new PizzaItemDto(
                item.PizzaType,
                [.. item.Toppings.Select(t => new PizzaToppingsDto(t.Name, t.Category, t.CoveringArea))]
            ))],
            order.SpecialInstructions
        ));
        
        return new GetOrdersResult(orderDtos);
    }
}
