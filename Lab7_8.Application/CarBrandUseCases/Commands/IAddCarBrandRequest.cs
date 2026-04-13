namespace Lab7_8.Application.CarBrandUseCases.Commands;

public interface IAddOrEditCarBrandRequest : IRequest
{
    CarBrand CarBrand { get; set; }
}