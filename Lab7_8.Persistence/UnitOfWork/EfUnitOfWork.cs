using Lab7_8.Persistence.Data;
using Lab7_8.Persistence.Repository;

namespace Lab7_8.Persistence.UnitOfWork;

public class EfUnitOfWork(AppDbContext context) : IUnitOfWork
{
    private readonly Lazy<IRepository<CarModel>> _modelRepository = new(() => new EfRepository<CarModel>(context));
    private readonly Lazy<IRepository<CarBrand>> _brandRepository = new(() => new EfRepository<CarBrand>(context));

    public IRepository<CarModel> CarModelRepository => _modelRepository.Value;
    public IRepository<CarBrand> CarBrandRepository => _brandRepository.Value;

    public async Task SaveAllAsync() => await context.SaveChangesAsync();
    public async Task DeleteDataBaseAsync() => await context.Database.EnsureDeletedAsync();
    public async Task CreateDataBaseAsync() => await context.Database.EnsureCreatedAsync();
}