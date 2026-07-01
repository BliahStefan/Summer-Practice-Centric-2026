using SP2026.Business.Models;

namespace SP2026.Business.Services.Interfaces;

public interface ITestService
{
    Task<IEnumerable<TestModel>> GetAll();

    Task<TestModel> GetById(Guid id);

    Task Create(TestModel model);

    Task Update(Guid id, TestModel model);

    Task Delete(Guid id);
}
