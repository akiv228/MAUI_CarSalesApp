namespace Lab7_8.Application.CarBrandUseCases.Queries;

public sealed record GetByIdCarBrandRequest(int Id) : IRequest<CarBrand?>;

internal class GetByIdCarBrandRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetByIdCarBrandRequest, CarBrand?>
{
    public async Task<CarBrand?> Handle(GetByIdCarBrandRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.CarBrandRepository.GetByIdAsync(request.Id, cancellationToken);
    }
}