using Moq;
using Shouldly;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace SP2026.UnitTest.Services
{
    public class IngredientServiceTest
    {
        private readonly Mock<IIngredientRepository> _ingredientRepositoryMock = new();
        private readonly IngredientService _sut;

        public IngredientServiceTest()
        {
            _sut = new IngredientService(_ingredientRepositoryMock.Object);
        }

        [Fact]
        public async Task When_AddIngredientAsync_AndIngredientExists_Then_ThrowsElementAlreadyExists()
        {
            var ingredientName = "Salt";
            var existingEntity = new IngredientEntity { Id = Guid.NewGuid(), Name = ingredientName };

            _ingredientRepositoryMock.Setup(r => r.GetByNameAsync(ingredientName)).ReturnsAsync(existingEntity);

            await Should.ThrowAsync<ElementAlreadyExists>(async () => await _sut.AddIngredientAsync(ingredientName));
        }

        [Fact]
        public async Task When_AddIngredientAsync_AndUpdateFails_Then_ThrowsDBUpdateException()
        {
            var ingredientName = "Salt";

            _ingredientRepositoryMock.Setup(r => r.GetByNameAsync(ingredientName)).ReturnsAsync((IngredientEntity?)null);
            _ingredientRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<IngredientEntity>())).ReturnsAsync((IngredientEntity?)null);

            await Should.ThrowAsync<DBUpdateException>(async () => await _sut.AddIngredientAsync(ingredientName));
        }

        [Fact]
        public async Task When_AddIngredientAsync_WithValidName_Then_ReturnsIngredient()
        {
            var ingredientName = "Salt";
            var savedEntity = new IngredientEntity { Id = Guid.NewGuid(), Name = ingredientName };

            _ingredientRepositoryMock.Setup(r => r.GetByNameAsync(ingredientName)).ReturnsAsync((IngredientEntity?)null);
            _ingredientRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<IngredientEntity>())).ReturnsAsync(savedEntity);

            var result = await _sut.AddIngredientAsync(ingredientName);

            result.ShouldNotBeNull();
            result.Name.ShouldBe(ingredientName);
            _ingredientRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<IngredientEntity>()), Times.Once);
        }

        [Fact]
        public async Task When_GetIngredientsAsync_AndRepositoryReturnsNull_Then_ThrowsDBFetchException()
        {
            _ingredientRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync((List<IngredientEntity>?)null);

            await Should.ThrowAsync<DBFetchException>(async () => await _sut.GetIngredientsAsync());
        }

        [Fact]
        public async Task When_GetIngredientsAsync_AndRepositoryReturnsList_Then_ReturnsListOfIngredients()
        {
            var entities = new List<IngredientEntity>
            {
                new IngredientEntity { Id = Guid.NewGuid(), Name = "Salt" },
                new IngredientEntity { Id = Guid.NewGuid(), Name = "Pepper" }
            };

            _ingredientRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);

            var result = await _sut.GetIngredientsAsync();

            result.ShouldNotBeNull();
            result.Count.ShouldBe(2);
            _ingredientRepositoryMock.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task When_ValidateIngredientIdsAsync_WithInvalidId_Then_ThrowsElementNotFoundException()
        {
            var invalidId = Guid.NewGuid();
            var ids = new List<Guid> { invalidId };

            _ingredientRepositoryMock
                .Setup(r => r.GetByIdsAsync(It.IsAny<List<Guid>>()))
                .ReturnsAsync(new List<IngredientEntity>());

            await Should.ThrowAsync<ElementNotFoundException>(async () =>
                await _sut.ValidateIngredientIdsAsync(ids));
        }

        [Fact]
        public async Task When_ValidateIngredientIdsAsync_WithAllValidIds_Then_CompletesSuccessfully()
        {
            var validId = Guid.NewGuid();
            var ids = new List<Guid> { validId };
            var existingEntity = new IngredientEntity { Id = validId, Name = "Salt" };

            _ingredientRepositoryMock
                .Setup(r => r.GetByIdsAsync(It.IsAny<List<Guid>>()))
                .ReturnsAsync(new List<IngredientEntity> { existingEntity });

            
            await _sut.ValidateIngredientIdsAsync(ids);

            _ingredientRepositoryMock.Verify(r => r.GetByIdsAsync(It.IsAny<List<Guid>>()), Times.Once);
        }
    }
}