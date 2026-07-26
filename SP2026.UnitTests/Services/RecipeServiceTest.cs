
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Shouldly;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Recipe;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;



namespace SP2026.UnitTests.Services
{
    public class RecipeServiceTest
    {
        private readonly Mock<IRecipeRepository> _recipeRepositoryMock = new();
        private readonly Mock<IIngredientService> _ingredientServiceMock = new();
        private readonly Mock<IUserInfoService> _userInfoServiceMock = new();
        private readonly Mock<IValidator<CreateRecipeRequest>> _createValidatorMock = new();
        private readonly Mock<IValidator<EditRecipeRequest>> _editValidatorMock = new();

        private readonly RecipeService _sut;

        public RecipeServiceTest()
        {
            _sut = new RecipeService(
                _recipeRepositoryMock.Object,
                _ingredientServiceMock.Object,
                _userInfoServiceMock.Object,
                _createValidatorMock.Object,
                _editValidatorMock.Object);
        }
        [Fact]

        public async Task When_GetByIdAsync_AndRecipeExists_Then_ReturnsRecipeDetailDTO()
        {
            var recipeId = Guid.NewGuid();
            var recipeEntity = new RecipeEntity
            {
                Id = recipeId,
                UserId = Guid.NewGuid(),
            };

            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync(recipeEntity);

            var result = await _sut.GetByIdAsync(recipeId);

            result.ShouldNotBeNull();

            result.Id.ShouldBe(recipeId);

            _recipeRepositoryMock.Verify(r => r.GetByIdAsync(recipeId), Times.Once);



        }
        [Fact]
        public async Task When_GetByIdAsync_AndRecipeDoesNotExist_Then_ReturnsNull()
        {
            var recipeId = Guid.NewGuid();

            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync((RecipeEntity?)null);

            var result = await _sut.GetByIdAsync(recipeId);

            result.ShouldBeNull();

            _recipeRepositoryMock.Verify(r => r.GetByIdAsync(recipeId), Times.Once);
        }
        [Fact]
        public async Task When_UploadRecipeAsyncWithValidRequest_Then_CreatesAndReturnsDto()
        {
            var request = new CreateRecipeRequest
            {
                RecipeIngredients = new List<AddIngredient>
                {
                    new AddIngredient { IngredientId = Guid.NewGuid(), Quantity = 200, MeasurementUnit = 1 }
                }
            };
            var userId = Guid.NewGuid();

            _createValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(userId);
            _recipeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<RecipeEntity>())).ReturnsAsync((RecipeEntity e) => e);

            var result = await _sut.UploadRecipeAsync(request);

            result.ShouldNotBeNull();
            _ingredientServiceMock.Verify(i => i.ValidateIngredientIdsAsync(It.IsAny<List<Guid>>()), Times.Once);
            _recipeRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RecipeEntity>()), Times.Once);
        }
        [Fact]
        public async Task When_UploadRecipeAsyncFailsToSave_Then_ThrowsDBFetchException()
        {
            var request = new CreateRecipeRequest { RecipeIngredients = new List<AddIngredient>() };

            _createValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(Guid.NewGuid());
            _recipeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<RecipeEntity>())).ReturnsAsync((RecipeEntity?)null);

            await Should.ThrowAsync<DBFetchException>(async () => await _sut.UploadRecipeAsync(request));
        }
        [Fact]
        public async Task When_EditRecipeAsyncAndUserIsNotOwnerOrAdmin_Then_ThrowsUnauthorizedException()
        {
            var editRequest = new EditRecipeRequest { Id = Guid.NewGuid(), AddedIngredients = new List<AddIngredient>(), RemovedIngredients = new List<Guid>() };
            var existingRecipe = new RecipeEntity { Id = editRequest.Id, UserId = Guid.NewGuid() }; 
            var currentUserId = Guid.NewGuid();

            _editValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(editRequest.Id)).ReturnsAsync(existingRecipe);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(currentUserId);
            _userInfoServiceMock.Setup(u => u.IsAdmin()).Returns(false);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.EditRecipeAsync(editRequest));
        }

        [Fact]
        public async Task When_EditRecipeAsyncWithValidRequestAndUserIsOwner_Then_UpdatesAndReturnsDto()
        {
            var userId = Guid.NewGuid();
            var editRequest = new EditRecipeRequest
            {
                Id = Guid.NewGuid(),
                AddedIngredients = new List<AddIngredient>(),
                RemovedIngredients = new List<Guid>()
            };
            var existingRecipe = new RecipeEntity { Id = editRequest.Id, UserId = userId, RecipeIngredients = new List<RecipeIngredientEntity>() };

            _editValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(editRequest.Id)).ReturnsAsync(existingRecipe);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(userId);
            _recipeRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<RecipeEntity>())).ReturnsAsync((RecipeEntity e) => e);

            var result = await _sut.EditRecipeAsync(editRequest);

            result.ShouldNotBeNull();
            result.Id.ShouldBe(editRequest.Id);
            _recipeRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<RecipeEntity>()), Times.Once);
        }

        [Fact]
        public async Task When_DeleteRecipeAsyncAndRecipeNotFound_Then_ThrowsElementNotFoundException()
        {
            var recipeId = Guid.NewGuid();
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync((RecipeEntity?)null);

            await Should.ThrowAsync<ElementNotFoundException>(async () => await _sut.DeleteRecipeAsync(recipeId));
        }

        [Fact]
        public async Task When_DeleteRecipeAsyncWithValidId_Then_ReturnsTrue()
        {
            var userId = Guid.NewGuid();
            var recipeId = Guid.NewGuid();
            var existingRecipe = new RecipeEntity { Id = recipeId, UserId = userId };

            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync(existingRecipe);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(userId);
            _recipeRepositoryMock.Setup(r => r.DeleteAsync(recipeId)).ReturnsAsync(true);

            var result = await _sut.DeleteRecipeAsync(recipeId);

            result.ShouldBeTrue();
            _recipeRepositoryMock.Verify(r => r.DeleteAsync(recipeId), Times.Once);
        }
    }
    
}
