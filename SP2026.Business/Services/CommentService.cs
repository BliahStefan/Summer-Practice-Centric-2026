using SP2026.Business.Models.Comments;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Repositories.Interfaces;
using SP2026.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Infrastructure.Entities;
using Mapster;
using FluentValidation;

namespace SP2026.Business.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IRecipeRepository _recipeRepository;
        private readonly IUserInfoService _userInfoService;
        private readonly IValidator<CreateCommentRequest> _createCommentValidator;
        private readonly IValidator<EditCommentRequest> _editCommentValidator;

        public CommentService(ICommentRepository commentRepository, IRecipeRepository recipeRepository, IUserInfoService userInfoService, IValidator<CreateCommentRequest> createCommentValidator, IValidator<EditCommentRequest> editCommentValidator)
        {
            _commentRepository = commentRepository;
            _recipeRepository = recipeRepository;
            _userInfoService = userInfoService;
            _createCommentValidator = createCommentValidator;
            _editCommentValidator = editCommentValidator;
        }

        public async Task<List<Comment>> GetRecipeCommentsAsync(Guid recipeId)
        {
            var commentEntities = await _commentRepository.GetRecipeCommentsAsync(recipeId);
            return commentEntities
                .OrderByDescending(c => c.UpdatedAt)
                .Adapt<List<Comment>>();
        }

        public async Task<Comment> PostCommentAsync(CreateCommentRequest createComment)
        {
            _createCommentValidator.ValidateAndThrow(createComment);

            var userId = _userInfoService.GetCurrentUserId();

            var recipeEntity = await _recipeRepository.GetByIdAsync(createComment.RecipeId);
            if (recipeEntity is null) throw new ElementNotFoundException($"Could not find recipe with id {createComment.RecipeId}");

            var commentEntity = new RecipeCommentEntity
            {
                RecipeId = recipeEntity.Id,
                UserId = userId,
                Content = createComment.Content,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var savedComment = await _commentRepository.AddAsync(commentEntity);
            if (savedComment is null) throw new DBUpdateException("Could not save comment");

            return savedComment.Adapt<Comment>();
        }

        public async Task<Comment> EditCommentAsync(EditCommentRequest editComment)
        {
            _editCommentValidator.ValidateAndThrow(editComment);

            var commentEntity = await _commentRepository.GetByIdAsync(editComment.CommentId);
            if (commentEntity is null) throw new ElementNotFoundException($"Could not find comment with id {editComment.CommentId}");

            var userId = _userInfoService.GetCurrentUserId();
            var isAdmin = _userInfoService.IsAdmin();
            if (commentEntity.UserId != userId && !isAdmin) throw new UnauthorizedException("You can not edit comments of other users");

            commentEntity.Content = editComment.Content;
            commentEntity.UpdatedAt = DateTime.UtcNow;

            var updatedComment = await _commentRepository.UpdateAsync(commentEntity);
            if (updatedComment is null) throw new DBUpdateException("Could not update comment");

            return updatedComment.Adapt<Comment>();
        }

        

        public async Task DeleteCommentAsync(Guid commentId)
        {
            var commentEntity = await _commentRepository.GetByIdAsync(commentId);
            if (commentEntity is null) throw new ElementNotFoundException($"Could not find comment with id {commentId}");

            var userId = _userInfoService.GetCurrentUserId();
            if (userId != commentEntity.UserId && !_userInfoService.IsAdmin()) throw new UnauthorizedAccessException("You can not delete comments of other users");

            await _commentRepository.DeleteAsync(commentId);
        }

       
    }
}
