using Lab7_8.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lab7_8.Domain.Abstractions;

public interface IUnitOfWork
{
    IRepository<CarBrand> CarBrandRepository { get; }
    IRepository<CarModel> CarModelRepository { get; }
    Task SaveAllAsync();
    Task DeleteDataBaseAsync();
    Task CreateDataBaseAsync();
}