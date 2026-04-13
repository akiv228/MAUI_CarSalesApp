namespace Lab7_8.Application.CarBrandUseCases.Commands;

public sealed class EditCarBrandRequest : IAddOrEditCarBrandRequest
{
    public CarBrand CarBrand { get; set; }
}

internal class EditCarBrandRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditCarBrandRequest>
{
    public async Task Handle(EditCarBrandRequest request, CancellationToken cancellationToken)
    {
        await unitOfWork.CarBrandRepository.UpdateAsync(request.CarBrand, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}