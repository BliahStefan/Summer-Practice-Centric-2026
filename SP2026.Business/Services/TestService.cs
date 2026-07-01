using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services;

public class TestService : ITestService
{
    private readonly IRepository<TestEntity> _repository;

    public TestService(IRepository<TestEntity> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TestModel>> GetAll()
    {
        var models = await _repository.GetAllAsync();

        return models.Adapt<IEnumerable<TestModel>>();
    }

    public async Task<TestModel> GetById(Guid id)
    {
        var model = await _repository.GetByIdAsync(id);

        if (model == null) throw new KeyNotFoundException("Entity not found");

        return model.Adapt<TestModel>();
    }

    public async Task Create(TestModel model)
    {
        var entity = model.Adapt<TestEntity>();
        _repository.Add(entity);
        await _repository.SaveChangesAsync();
    }

    public async Task Update(Guid id, TestModel model)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException("Entity not found");

        entity = model.Adapt(entity);

        _repository.Update(entity);
        await _repository.SaveChangesAsync();
    }

    public async Task Delete(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException("Entity not found");

        _repository.Remove(entity);
        await _repository.SaveChangesAsync();
    }
}
