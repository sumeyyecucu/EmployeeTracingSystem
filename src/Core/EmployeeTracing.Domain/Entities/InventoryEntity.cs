using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities;

public class InventoryEntity : IEntity
{
    public Guid Id { get; set; }
    public string? Brand { get; private set; }
    public string? Model { get;private set; }
    public int SerialNumber { get;private set; }
    public ICollection<PhotoEntity>? Photos { get; private set; }
    public State State { get;private set; }
    public Guid? DebitId { get; set; }
    public Guid InventoryTypeId { get; set; }

    private InventoryEntity(string brand, string model, int serialNumber,  State state)
    {
        Brand = brand;
        Model = model;
        SerialNumber = serialNumber;
        State = state;
        
    }

    public static InventoryEntity Create(string brand, string model, int serialNumber,
        State state)
    {
        if (string.IsNullOrWhiteSpace(brand))
        {
            throw new ArgumentException("Brand name cannot be empty");
        }

        if (serialNumber <= 0)
        {
            throw new ArgumentException("Serial number must be greater than zero");
        }

        

        return new InventoryEntity(brand, model, serialNumber, state);
    }
}

public enum State
{
    BrandNew=0,
    Used=1,
}