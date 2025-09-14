using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeTracing.Application.Features.Commands.Inventory.CreateInventory;

public class CreateInventoryCommandRequest : IRequest <CreateInventoryCommandResponse>
{
    public Guid Id { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public State State { get; set; }
    public Guid InventoryTypeId { get; set; }
    
   
}