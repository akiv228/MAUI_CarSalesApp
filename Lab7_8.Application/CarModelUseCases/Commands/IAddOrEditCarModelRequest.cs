namespace Lab7_8.Application.CarModelUseCases.Commands;

public interface IAddOrEditCarModelRequest : IRequest
{
    CarModel CarModel { get; set; }
}