using FluentValidation;
using FluentValidation.Results;
using Moq;
using Shouldly;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Comments;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SP2026.UnitTests.Services
{
    public class CommentServiceTest
    {
        private readonly Mock<ICommentRepository> _commentRepositoryMock = new();
        private readonly Mock<IRecipeRepository> _recipeRepositoryMock = new();
        private readonly Mock<IUserInfoService> _userInfoServiceMock = new();
        private readonly Mock<IValidator<CreateCommentRequest>> _createCommentValidatorMock = new();
        private readonly Mock<IValidator<EditCommentRequest>> _editCommentValidatorMock = new();

        private readonly CommentService _sut;

        public CommentServiceTest()
        {
            _sut = new CommentService(
                _commentRepositoryMock.Object,
                _recipeRepositoryMock.Object,
                _userInfoServiceMock.Object,
                _createCommentValidatorMock.Object,
                _editCommentValidatorMock.Object);
        }


        [Fact]
        public async Task When_GetRecipeCommentsAsync_Then_ReturnsMappedComments()
        {
            var recipeId = Guid.NewGuid();
            var commentEntities = new List<RecipeCommentEntity>
            {
                new() { Id = Guid.NewGuid(), RecipeId = recipeId, Content = "First Comment", UpdatedAt = DateTime.UtcNow.AddMinutes(-5) },
                new() { Id = Guid.NewGuid(), RecipeId = recipeId, Content = "Latest Comment", UpdatedAt = DateTime.UtcNow }
            };

            _commentRepositoryMock.Setup(r => r.GetRecipeCommentsAsync(recipeId)).ReturnsAsync(commentEntities);

            var result = await _sut.GetRecipeCommentsAsync(recipeId);

            result.ShouldNotBeNull();
            result.Count.ShouldBe(2);
            _commentRepositoryMock.Verify(r => r.GetRecipeCommentsAsync(recipeId), Times.Once);
        }



        [Fact]
        public async Task When_PostCommentAsync_AndValidRequest_Then_CreatesAndReturnsComment()
        {
            var recipeId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var request = new CreateCommentRequest { RecipeId = recipeId, Content = "Nice recipe!" };
            var recipeEntity = new RecipeEntity { Id = recipeId };

            _createCommentValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(userId);
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync(recipeEntity);
            _commentRepositoryMock.Setup(r => r.AddAsync(It.IsAny<RecipeCommentEntity>())).ReturnsAsync((RecipeCommentEntity e) => e);

            var result = await _sut.PostCommentAsync(request);

            result.ShouldNotBeNull();
            result.Content.ShouldBe(request.Content);
            _recipeRepositoryMock.Verify(r => r.GetByIdAsync(recipeId), Times.Once);
            _commentRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RecipeCommentEntity>()), Times.Once);
        }

        [Fact]
        public async Task When_PostCommentAsync_AndRecipeDoesNotExist_Then_ThrowsElementNotFoundException()
        {
            var recipeId = Guid.NewGuid();
            var request = new CreateCommentRequest { RecipeId = recipeId, Content = "Nice recipe!" };

            _createCommentValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(Guid.NewGuid());
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync((RecipeEntity?)null);

            await Should.ThrowAsync<ElementNotFoundException>(async () => await _sut.PostCommentAsync(request));
        }

        [Fact]
        public async Task When_PostCommentAsyncFailsToSave_Then_ThrowsDBUpdateException()
        {
            var recipeId = Guid.NewGuid();
            var request = new CreateCommentRequest { RecipeId = recipeId, Content = "Nice recipe!" };
            var recipeEntity = new RecipeEntity { Id = recipeId };

            _createCommentValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(Guid.NewGuid());
            _recipeRepositoryMock.Setup(r => r.GetByIdAsync(recipeId)).ReturnsAsync(recipeEntity);
            _commentRepositoryMock.Setup(r => r.AddAsync(It.IsAny<RecipeCommentEntity>())).ReturnsAsync((RecipeCommentEntity?)null);

            await Should.ThrowAsync<DBUpdateException>(async () => await _sut.PostCommentAsync(request));
        }


        [Fact]
        public async Task When_EditCommentAsync_AndCommentDoesNotExist_Then_ThrowsElementNotFoundException()
        {
            var request = new EditCommentRequest { CommentId = Guid.NewGuid(), Content = "Updated context" };
            _editCommentValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _commentRepositoryMock.Setup(r => r.GetByIdAsync(request.CommentId)).ReturnsAsync((RecipeCommentEntity?)null);

            await Should.ThrowAsync<ElementNotFoundException>(async () => await _sut.EditCommentAsync(request));
        }

        [Fact]
        public async Task When_EditCommentAsync_AndUserIsNotOwnerOrAdmin_Then_ThrowsUnauthorizedException()
        {
            var request = new EditCommentRequest { CommentId = Guid.NewGuid(), Content = "Updated context" };
            var existingComment = new RecipeCommentEntity { Id = request.CommentId, UserId = Guid.NewGuid() };

            _editCommentValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _commentRepositoryMock.Setup(r => r.GetByIdAsync(request.CommentId)).ReturnsAsync(existingComment);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(Guid.NewGuid());
            _userInfoServiceMock.Setup(u => u.IsAdmin()).Returns(false);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.EditCommentAsync(request));
        }

        [Fact]
        public async Task When_EditCommentAsyncWithValidRequestAndUserIsOwner_Then_UpdatesAndReturnsComment()
        {
            var userId = Guid.NewGuid();
            var request = new EditCommentRequest { CommentId = Guid.NewGuid(), Content = "Updated content" };
            var existingComment = new RecipeCommentEntity { Id = request.CommentId, UserId = userId, Content = "Original content" };

            _editCommentValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _commentRepositoryMock.Setup(r => r.GetByIdAsync(request.CommentId)).ReturnsAsync(existingComment);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(userId);
            _commentRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<RecipeCommentEntity>())).ReturnsAsync((RecipeCommentEntity e) => e);

            var result = await _sut.EditCommentAsync(request);

            result.ShouldNotBeNull();
            result.Content.ShouldBe(request.Content);
            _commentRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<RecipeCommentEntity>()), Times.Once);
        }

        [Fact]
        public async Task When_EditCommentAsyncFailsToSave_Then_ThrowsDBUpdateException()
        {
            var userId = Guid.NewGuid();
            var request = new EditCommentRequest { CommentId = Guid.NewGuid(), Content = "Updated content" };
            var existingComment = new RecipeCommentEntity { Id = request.CommentId, UserId = userId };

            _editCommentValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _commentRepositoryMock.Setup(r => r.GetByIdAsync(request.CommentId)).ReturnsAsync(existingComment);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(userId);
            _commentRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<RecipeCommentEntity>())).ReturnsAsync((RecipeCommentEntity?)null);

            await Should.ThrowAsync<DBUpdateException>(async () => await _sut.EditCommentAsync(request));
        }

      

        [Fact]
        public async Task When_DeleteCommentAsync_AndCommentNotFound_Then_ThrowsElementNotFoundException()
        {
            var commentId = Guid.NewGuid();
            _commentRepositoryMock.Setup(r => r.GetByIdAsync(commentId)).ReturnsAsync((RecipeCommentEntity?)null);

            await Should.ThrowAsync<ElementNotFoundException>(async () => await _sut.DeleteCommentAsync(commentId));
        }

        [Fact]
        public async Task When_DeleteCommentAsync_AndUserIsNotOwnerOrAdmin_Then_ThrowsUnauthorizedAccessException()
        {
            var commentId = Guid.NewGuid();
            var existingComment = new RecipeCommentEntity { Id = commentId, UserId = Guid.NewGuid() };

            _commentRepositoryMock.Setup(r => r.GetByIdAsync(commentId)).ReturnsAsync(existingComment);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(Guid.NewGuid());
            _userInfoServiceMock.Setup(u => u.IsAdmin()).Returns(false);

            await Should.ThrowAsync<UnauthorizedAccessException>(async () => await _sut.DeleteCommentAsync(commentId));
        }

        [Fact]
        public async Task When_DeleteCommentAsyncWithValidId_Then_ExecutesSuccessfully()
        {
            var userId = Guid.NewGuid();
            var commentId = Guid.NewGuid();
            var existingComment = new RecipeCommentEntity { Id = commentId, UserId = userId };

            _commentRepositoryMock.Setup(r => r.GetByIdAsync(commentId)).ReturnsAsync(existingComment);
            _userInfoServiceMock.Setup(u => u.GetCurrentUserId()).Returns(userId);
            _commentRepositoryMock.Setup(r => r.DeleteAsync(commentId)).ReturnsAsync(true);

            await _sut.DeleteCommentAsync(commentId);

            _commentRepositoryMock.Verify(r => r.DeleteAsync(commentId), Times.Once);
        }

    }
}