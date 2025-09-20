

using Common.Messaging.Events;
using MassTransit;
using PizzaOrdering.API.Models.Dtos;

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
        RuleFor(x => x.PizzaOrder.PizzaItem).NotNull().WithMessage("Pizza item is required.");
        RuleFor(x => x.PizzaOrder.PizzaItem.PizzaToppings).NotEmpty().WithMessage("At least one topping is required.");
    }
}
public class CreatePizzaOrderCommandHandler(IDocumentSession dbSession, IPublishEndpoint publish) : IRequestHandler<CreatePizzaOrderCommand, CreatePizzaOrderResult>
{
    public async Task<CreatePizzaOrderResult> Handle(CreatePizzaOrderCommand command, CancellationToken cancellationToken)
    {
        var pizzaOrderDto = command.PizzaOrder;
        var pizzaOrder = CreatePizzaOrder(pizzaOrderDto);

        dbSession.Store(pizzaOrder);
        await dbSession.SaveChangesAsync(cancellationToken);
        await PublishOrderCreatedEvent(pizzaOrder, cancellationToken);
        return new CreatePizzaOrderResult(pizzaOrder.Id);
    }

    private static Models.PizzaOrder CreatePizzaOrder(PizzaOrderDto pizzaOrderDto)
    {
        return new Models.PizzaOrder
        {
            CustomerName = pizzaOrderDto.CustomerName,
            OrderDate = DateTime.UtcNow,
            SpecialInstructions = pizzaOrderDto.SpecialInstructions,
            PizzaType = pizzaOrderDto.PizzaItem.PizzaType,
            Toppings = [.. pizzaOrderDto.PizzaItem.PizzaToppings.Select(t => new PizzaTopping
            {
                Name = t.Name,
                Category = t.Category,
                CoveringArea = t.CoveringArea
            })],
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
            (int)pizzaOrder.PizzaType,
             [.. pizzaOrder.Toppings
            .Select(t => (t.Name, t.Category, (int)t.CoveringArea))],
            pizzaOrder.SpecialInstructions
        );
        await publish.Publish(orderCreatedEvent, cancellationToken);
    }
}
