namespace Lab7_8.Application.CarModelUseCases.Commands;

public sealed class EditCarModelRequest : IAddOrEditCarModelRequest
{
    public CarModel CarModel { get; set; }
}

internal class EditCarModelRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditCarModelRequest>
{
    public async Task Handle(EditCarModelRequest request, CancellationToken cancellationToken)
    {
        await unitOfWork.CarModelRepository.UpdateAsync(request.CarModel, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}