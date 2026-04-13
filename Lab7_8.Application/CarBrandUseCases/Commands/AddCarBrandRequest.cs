namespace Lab7_8.Application.CarBrandUseCases.Commands;

public sealed class AddCarBrandRequest : IAddOrEditCarBrandRequest
{
    public CarBrand CarBrand { get; set; }
}

internal class AddCarBrandRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddCarBrandRequest>
{
    public async Task Handle(AddCarBrandRequest request, CancellationToken cancellationToken)
    {
        await unitOfWork.CarBrandRepository.AddAsync(request.CarBrand, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}