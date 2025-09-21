

using Microsoft.Extensions.Logging;

namespace PizzaOrdering.API.PizzaOrder.CreateOrder;

public record CreatePizzaOrderCommand(PizzaOrderDto PizzaOrder) : IRequest<CreatePizzaOrderResult>;
public record CreatePizzaOrderResult(Guid OrderId);
public class CreatePizzaOrderCommandValidator: AbstractValidator<CreatePizzaOrderCommand>
{
    public CreatePizzaOrderCommandValidator()
    {
        RuleFor(x => x.PizzaOrder.CustomerName).NotEmpty().WithMessage("Customer name is required.");
        RuleFor(x => x.PizzaOrder.AddressLine1).NotEmpty().WithMessage("Address Line 1 is required.");
        RuleFor(x => x.PizzaOrder.City).NotEmpty().WithMessage("City is required.");
        RuleFor(x => x.PizzaOrder.State).NotEmpty().WithMessage("State is required.");
        RuleFor(x => x.PizzaOrder.ZipCode).NotEmpty().WithMessage("Zip Code is required.");
        RuleFor(x => x.PizzaOrder.PizzaItems).NotNull().WithMessage("Pizza items is required.");
    }
}
public class CreatePizzaOrderCommandHandler(IDocumentSession dbSession, ILogger<CreatePizzaOrderCommandHandler> logger, IPublishEndpoint publish) : IRequestHandler<CreatePizzaOrderCommand, CreatePizzaOrderResult>
{
    public async Task<CreatePizzaOrderResult> Handle(CreatePizzaOrderCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Handling CreatePizzaOrderCommand for customer: {CustomerName}", command.PizzaOrder.CustomerName);
        var pizzaOrderDto = command.PizzaOrder;
        var pizzaOrder = CreatePizzaOrder(pizzaOrderDto);

        logger.LogInformation("Storing pizza order for customer: {CustomerName}", pizzaOrder.CustomerName);
        dbSession.Store(pizzaOrder);
        await dbSession.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Pizza order stored with ID: {OrderId}", pizzaOrder.Id);
        logger.LogInformation("Publishing PizzaOrderCreatedEvent for order ID: {OrderId}", pizzaOrder.Id);
        await PublishOrderCreatedEvent(pizzaOrder, cancellationToken);

        logger.LogInformation("PizzaOrderCreatedEvent published for order ID: {OrderId}", pizzaOrder.Id);
        return new CreatePizzaOrderResult(pizzaOrder.Id);
    }

    private static Models.PizzaOrder CreatePizzaOrder(PizzaOrderDto pizzaOrderDto)
    {
        return new Models.PizzaOrder
        {
            CustomerName = pizzaOrderDto.CustomerName,
            OrderDate = DateTime.UtcNow,
            SpecialInstructions = pizzaOrderDto.SpecialInstructions,
            PizzaItems = [.. pizzaOrderDto.PizzaItems.Select(item => new PizzaItem() { PizzaType = item.PizzaType,
                Toppings = [.. item.PizzaToppings.Select(t => new PizzaTopping
            {
                Name = t.Name,
                Category = t.Category,
                CoveringArea = t.CoveringArea
            })] })],
            OrderDeliverAddress = new Address
            {
                AddressLine1 = pizzaOrderDto.AddressLine1,
                AddressLine2 = pizzaOrderDto.AddressLine2,
                City = pizzaOrderDto.City,
                State = pizzaOrderDto.State,
                ZipCode = pizzaOrderDto.ZipCode
            }
        };
    }

    private async Task PublishOrderCreatedEvent(Models.PizzaOrder pizzaOrder, CancellationToken cancellationToken)
    {
        var orderCreatedEvent = new PizzaOrderCreatedEvent(
            pizzaOrder.Id,
            pizzaOrder.CustomerName,
            pizzaOrder.OrderDate,
            pizzaOrder.OrderDeliverAddress.AddressLine1,
            pizzaOrder.OrderDeliverAddress.AddressLine2,
            pizzaOrder.OrderDeliverAddress.City,
            pizzaOrder.OrderDeliverAddress.State,
            pizzaOrder.OrderDeliverAddress.ZipCode,
            [.. pizzaOrder.PizzaItems.Select(item => new PizzaItemEvent(
                (int) item.PizzaType,
                [.. item.Toppings.Select(t => ( t.Name, t.Category, (int)t.CoveringArea)) ]
            ))],
            pizzaOrder.SpecialInstructions
        );

        logger.LogInformation("Publishing PizzaOrderCreatedEvent for order ID: {OrderId}", pizzaOrder.Id);
        await publish.Publish(orderCreatedEvent, cancellationToken);
    }
}
