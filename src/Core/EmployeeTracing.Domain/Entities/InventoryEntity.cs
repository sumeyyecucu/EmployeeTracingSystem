using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities;

public class InventoryEntity : BaseEntity
{
    public string? Brand { get; private set; }
    public string? Model { get;private set; }
    public int SerialNumber { get;private set; }
    public ICollection<PhotoEntity>? Photos { get; private set; }
    public State State { get;private set; }
    public ICollection<DebitEntity>? Debits { get; set; }
    public Guid InventoryTypeId { get; set; }
    public InventoryTypeEntity InventoryType { get; set; }

    

    private InventoryEntity(Guid id,string brand, string model, int serialNumber,  State state, Guid inventoryTypeId)
    {
        Id = id;
        Brand = brand;
        Model = model;
        SerialNumber = serialNumber;
        State = state;
        InventoryTypeId = inventoryTypeId;
    }

    public static InventoryEntity Create(Guid id, string brand, string model, int serialNumber,
        State state, Guid inventoryTypeId)
    {
        if (string.IsNullOrWhiteSpace(brand))
        {
            throw new ArgumentException("Brand name cannot be empty");
        }

        if (serialNumber <= 0)
        {
            throw new ArgumentException("Serial number must be greater than zero");
        }

        

        return new InventoryEntity(id, brand, model, serialNumber, state,  inventoryTypeId);
    }
}

public enum State
{
    BrandNew=0,
    Used=1,
}