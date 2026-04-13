namespace Lab7_8.Application.CarModelUseCases.Queries;

public sealed record GetByIdCarModelRequest(int Id) : IRequest<CarModel?>;

internal class GetByIdCarModelRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetByIdCarModelRequest, CarModel?>
{
    public async Task<CarModel?> Handle(GetByIdCarModelRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.CarModelRepository.GetByIdAsync(request.Id, cancellationToken);
    }
}