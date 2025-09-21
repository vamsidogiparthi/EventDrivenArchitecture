namespace PizzaOrdering.API.Models;

public class PizzaOrder
{
    public Guid Id { get; set; }
    public List<PizzaItem> PizzaItems { get; set; } = [];
    public DateTime OrderDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Address OrderDeliverAddress { get; set; } = new();
    public string SpecialInstructions { get; set; } = string.Empty;
}


public class PizzaItem
{
    public PizzaType PizzaType { get; set; }
    public List<PizzaTopping> Toppings { get; set; } = [];
}
public class PizzaTopping
{
    public string Name { get; set; } = string.Empty;
    public int Category { get; set; } // 1 = Meat, 2 = Veggie, 3 = Cheese
    public CoveringArea CoveringArea { get; set; }

}

public class Address
{
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
}