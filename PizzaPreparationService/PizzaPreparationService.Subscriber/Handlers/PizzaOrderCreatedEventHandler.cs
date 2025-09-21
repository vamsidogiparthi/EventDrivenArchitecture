

using System.Text.Json;

namespace PizzaPreparationService.Subscriber.Handlers;


public class PizzaOrderCreatedEventHandler(ILogger<PizzaOrderCreatedEventHandler> logger) : IConsumer<PizzaOrderCreatedEvent>
{
    public Task Consume(ConsumeContext<PizzaOrderCreatedEvent> context)
    {
        logger.LogInformation("Received PizzaOrderCreatedEvent for Order ID: {OrderId}, Customer: {CustomerName}", context.Message.OrderId, context.Message.CustomerName);
        logger.LogInformation("Order Details: Address: {AddressLine1}, {City}, {State}, {Zipcode}", context.Message.AddressLine1, context.Message.City, context.Message.State, context.Message.Zipcode);
        logger.LogInformation("Recieved {Event}", JsonSerializer.Serialize(context.Message, options: new() { WriteIndented = true }));
        logger.LogInformation("Recieved {Event} with pizzaITems", JsonSerializer.Serialize(context.Message.PizzaItems, options: new() { WriteIndented = true }));
        return Task.CompletedTask;
    }
}
