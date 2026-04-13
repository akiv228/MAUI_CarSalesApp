namespace Lab7_8.Application.CarModelUseCases.Queries;

public sealed record GetByBrandCarModelsRequest(int Id) : IRequest<IEnumerable<CarModel>>;

internal class GetByBrandCarModelsRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetByBrandCarModelsRequest, IEnumerable<CarModel>>
{
    public async Task<IEnumerable<CarModel>> Handle(GetByBrandCarModelsRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.CarModelRepository.ListAsync(x => x.CarBrandId == request.Id, cancellationToken);
    }
}