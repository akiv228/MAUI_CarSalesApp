namespace Lab7_8.Application.CarModelUseCases.Queries;

public sealed record GetAllCarModelsRequest() : IRequest<IEnumerable<CarModel>>;

internal class GetAllCarModelsRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCarModelsRequest, IEnumerable<CarModel>>
{
    public async Task<IEnumerable<CarModel>> Handle(GetAllCarModelsRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.CarModelRepository.ListAllAsync(cancellationToken);
    }
}