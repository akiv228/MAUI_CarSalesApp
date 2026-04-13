using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_8.Application.CarBrandUseCases.Queries;

public sealed record GetAllCarBrandsRequest() : IRequest<IEnumerable<CarBrand>>;

internal class GetAllCarBrandsRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCarBrandsRequest, IEnumerable<CarBrand>>
{
    public async Task<IEnumerable<CarBrand>> Handle(GetAllCarBrandsRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.CarBrandRepository.ListAllAsync(cancellationToken);
    }
}