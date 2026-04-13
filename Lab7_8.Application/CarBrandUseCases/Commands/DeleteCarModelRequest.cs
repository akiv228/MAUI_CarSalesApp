namespace Lab7_8.Application.CarModelUseCases.Commands;

public sealed record DeleteCarModelRequest(CarModel CarModel) : IRequest;

internal class DeleteCarModelRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCarModelRequest>
{
    public async Task Handle(DeleteCarModelRequest request, CancellationToken cancellationToken)
    {
        await unitOfWork.CarModelRepository.DeleteAsync(request.CarModel, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}