using SP2026.Business.Models.Comments;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Repositories.Interfaces;
using SP2026.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Infrastructure.Entities;
using Mapster;

namespace SP2026.Business.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IRecipeRepository _recipeRepository;
        private readonly IUserInfoService _userInfoService;

        public CommentService(ICommentRepository commentRepository, IRecipeRepository recipeRepository, IUserInfoService userInfoService)
        {
            _commentRepository = commentRepository;
            _recipeRepository = recipeRepository;
            _userInfoService = userInfoService;
        }

        public async Task<Comment> PostCommentAsync(CreateCommentRequest createComment)
        {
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

            var savedComment = await _commentRepository.UpdateAsync(commentEntity);
            if (savedComment is null) throw new DBUpdateException($"Could not save recipe");

            return savedComment.Adapt<Comment>();
        }

        public async Task<Comment> EditCommentAsync(EditCommentRequest editComment)
        {
            var commentEntity = await _commentRepository.GetByIdAsync(editComment.CommentId);
            if (commentEntity is null) throw new ElementNotFoundException($"Could not find comment with id {editComment.CommentId}");

            var userId = _userInfoService.GetCurrentUserId();
            if (userId != commentEntity.UserId || !_userInfoService.IsAdmin()) throw new UnauthorizedAccessException("You can not edit comments of other users");

            var 
        }

        

        public Task DeleteCommentAsync(Guid photoId)
        {
            throw new NotImplementedException();
        }
    }
}
