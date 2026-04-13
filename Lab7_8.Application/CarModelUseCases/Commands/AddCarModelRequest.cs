namespace Lab7_8.Application.CarModelUseCases.Commands;

public sealed class AddCarModelRequest : IAddOrEditCarModelRequest
{
    public CarModel CarModel { get; set; }
}

internal class AddCarModelRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddCarModelRequest>
{
    public async Task Handle(AddCarModelRequest request, CancellationToken cancellationToken)
    {
        await unitOfWork.CarModelRepository.AddAsync(request.CarModel, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}