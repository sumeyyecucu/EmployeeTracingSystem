namespace EmployeeTracing.Application.Features.Queries.Debit.GetAllDebits;

public class GetAllDebitsQueryResponse
{
    public Guid Id { get; set; }
    public DateTime? DeliveryDate { get;  set; }
    public DateTime? RevocationDate { get; set; }
    public Guid EmployeeId { get;  set; }
    public string EmployeeName { get;  set; }
    public Guid InventoryId { get; set; }
    public string InventoryBrand { get; set; }
    public string InventoryModel { get; set; }
    
}