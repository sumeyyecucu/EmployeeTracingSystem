using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Debit.UpdateDebit;

public class UpdateDebitCommandHandler :  IRequestHandler<UpdateDebitCommandRequest, UpdateDebitCommandResponse>
{
    private readonly IDebitReadRepo _debitReadRepo;
    private readonly IDebitWriteRepo _debitWriteRepo;
    private readonly IPhotoWriteRepo  _photoWriteRepo;

    public UpdateDebitCommandHandler(IDebitReadRepo debitReadRepo, IPhotoWriteRepo photoWriteRepo, IDebitWriteRepo debitWriteRepo)
    {
        _debitReadRepo = debitReadRepo;
        _photoWriteRepo = photoWriteRepo;
        _debitWriteRepo = debitWriteRepo;
    }

    public async Task<UpdateDebitCommandResponse> Handle(UpdateDebitCommandRequest request, CancellationToken cancellationToken)
    {
        var entity = await _debitReadRepo.GetWithIncludeAsync(request.Id);
        if (entity == null)
        {
            throw new NullReferenceException("Entity not found");
        }
        entity.Update(request.DeliveryDate,request.RevocationDate,request.EmployeeId,request.InventoryId);
        if (request.DeletedPhotoIds is { Count: > 0 } && entity.Photos is not null)
        {
            var toRemove = entity.Photos
                .Where(p => request.DeletedPhotoIds.Contains(p.Id))
                .ToList();

            // (Opsiyonel) fiziksel dosyayı da sil
            foreach (var p in toRemove)
            {
                if (!string.IsNullOrWhiteSpace(p.Path) && System.IO.File.Exists(p.Path))
                    System.IO.File.Delete(p.Path);

                // navigasyon koleksiyonundan çıkar
                entity.Photos.Remove(p);
            }

            // DB'den sil
            _photoWriteRepo.RemoveRange(toRemove);
        }

        _debitWriteRepo.Update(entity);
        await _debitWriteRepo.SaveAsync();
        return new UpdateDebitCommandResponse()
        {
            DebitId = entity.Id
        };
    }
}