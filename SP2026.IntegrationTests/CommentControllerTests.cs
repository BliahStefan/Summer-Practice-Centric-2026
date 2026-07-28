using FluentAssertions;
using SP2026.Business.Models.Auth;
using SP2026.Business.Models.Comments;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace SP2026.IntegrationTests
{
    public class CommentControllerTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task PostComment_WithValidData_ShouldReturnOkAndSaveToDatabase()
        {
            // Arrange
            var userId = UserId.userId;
            var testEmail = "text@email.ro";
            var testPassword = "password";

            var hashedPassword = GetHash(testPassword);

            var user = new UserEntity
            {
                Id = userId,
                Email = testEmail,
                Username = "testuser",
                PasswordHash = hashedPassword,
                Role = 0
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var recipeId = Guid.NewGuid();
            var recipe = new RecipeEntity
            {
                Id = recipeId,
                UserId = userId,
                RecipeName = "Test Recipe",
                Category = Category.Dessert,
                PrepTime = 10,
                Difficulty = Difficulty.Medium,
                Instructions = "Test instructions................................................................................. ......",
                Servings = 4,
                CookTime = 15,
                CreatedAt = DateTime.UtcNow
            };
            DbContext.Recipes.Add(recipe);
            await DbContext.SaveChangesAsync();

            var createCommentRequest = new CreateCommentRequest
            {
                RecipeId = recipeId,
                Content = "This recipe is amazing!"
            };

            // Act
            var response = await HttpClient.PostAsJsonAsync<CreateCommentRequest>("api/Comment", createCommentRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var savedComment = DbContext.RecipeComments.FirstOrDefault(c => c.RecipeId == recipeId && c.Content == "This recipe is amazing!");
            savedComment.Should().NotBeNull();
            savedComment!.UserId.Should().Be(userId);
            savedComment.Content.Should().Be("This recipe is amazing!");
            savedComment.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public async Task GetRecipeComments_WithValidRecipeId_ShouldReturnOkAndComments()
        {
            // Arrange
            var userId = UserId.userId;
            var testEmail = "text@email.ro";
            var testPassword = "password";

            var hasedPassword = GetHash(testPassword);

            var user = new UserEntity
            {
                Id = userId,
                Email = testEmail,
                Username = "testuser",
                PasswordHash = hasedPassword,
                Role = 0
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var loginRequest = new LoginRequest
            {
                Email = testEmail,
                Password = testPassword,
            };

            var ingredientId1 = Guid.NewGuid();
            var ingredientId2 = Guid.NewGuid();

            var ingredient1 = new IngredientEntity
            {
                Id = ingredientId1,
                Name = "Pasta"
            };
            var ingredient2 = new IngredientEntity
            {
                Id = ingredientId2,
                Name = "Eggs"
            };
            DbContext.Ingredients.AddRange(ingredient1, ingredient2);
            await DbContext.SaveChangesAsync();

            var recipeId = Guid.NewGuid();
            var recipe = new RecipeEntity
            {
                Id = recipeId,
                UserId = userId,
                RecipeName = "Pasta Carbonara",
                Category = Category.Lunch,
                PrepTime = 10,
                Difficulty = Difficulty.Medium,
                Instructions = "Clocoteste apa, fierbe pasta, amesteca cu oua si brânza....................................................................",
                Servings = 4,
                CookTime = 15,
                CreatedAt = DateTime.UtcNow
            };
            DbContext.Recipes.Add(recipe);
            await DbContext.SaveChangesAsync();

            var recipeIngredients = new List<RecipeIngredientEntity>
            {
                new RecipeIngredientEntity
                {
                    RecipeId = recipeId,
                    IngredientId = ingredientId1,
                    Quantity = 400,
                    MeasurementUnit = 0
                },
                new RecipeIngredientEntity
                {
                    RecipeId = recipeId,
                    IngredientId = ingredientId2,
                    Quantity = 6,
                    MeasurementUnit = 0
                }
            };
            DbContext.RecipeIngredients.AddRange(recipeIngredients);
            await DbContext.SaveChangesAsync();

            var comment1 = new RecipeCommentEntity
            {
                Id = Guid.NewGuid(),
                RecipeId = recipeId,
                UserId = userId,
                Content = "First comment",
                CreatedAt = DateTime.UtcNow.AddSeconds(-10),
                UpdatedAt = DateTime.UtcNow.AddSeconds(-10)
            };

            var comment2 = new RecipeCommentEntity
            {
                Id = Guid.NewGuid(),
                RecipeId = recipeId,
                UserId = userId,
                Content = "Second comment",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            DbContext.RecipeComments.AddRange(comment1, comment2);
            await DbContext.SaveChangesAsync();

            DbContext.ChangeTracker.Clear();

            // Act
            var response = await HttpClient.GetAsync($"api/Comment/recipe/{recipeId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var returnedComments = await response.Content.ReadFromJsonAsync<List<Comment>>();
            returnedComments.Should().NotBeNull();
            returnedComments!.Should().HaveCount(2);
            returnedComments.Should().Contain(c => c.Content == "First comment");
            returnedComments.Should().Contain(c => c.Content == "Second comment");
        }

        [Fact]
        public async Task EditComment_WithValidData_ShouldReturnOkAndUpdateComment()
        {
            // Arrange
            var userId = UserId.userId;
            var testEmail = "text@email.ro";
            var testPassword = "password";

            var hashedPassword = GetHash(testPassword);

            var user = new UserEntity
            {
                Id = userId,
                Email = testEmail,
                Username = "testuser",
                PasswordHash = hashedPassword,
                Role = 0
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var recipeId = Guid.NewGuid();
            var recipe = new RecipeEntity
            {
                Id = recipeId,
                UserId = userId,
                RecipeName = "Test Recipe",
                Category = Category.Breakfast,
                PrepTime = 10,
                Difficulty = Difficulty.Easy,
                Instructions = "Test instructions.......................................... .....................................................",
                Servings = 4,
                CookTime = 15,
                CreatedAt = DateTime.UtcNow
            };
            DbContext.Recipes.Add(recipe);
            await DbContext.SaveChangesAsync();

            var commentId = Guid.NewGuid();
            var comment = new RecipeCommentEntity
            {
                Id = commentId,
                RecipeId = recipeId,
                UserId = userId,
                Content = "Original comment",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            DbContext.RecipeComments.Add(comment);
            await DbContext.SaveChangesAsync();

            var editCommentRequest = new EditCommentRequest
            {
                CommentId = commentId,
                Content = "Updated comment"
            };

            // Act
            var response = await HttpClient.PutAsJsonAsync<EditCommentRequest>("api/Comment", editCommentRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            DbContext.ChangeTracker.Clear();

            var updatedComment = DbContext.RecipeComments.FirstOrDefault(c => c.Id == commentId);
            updatedComment.Should().NotBeNull();
            updatedComment!.Content.Should().Be(editCommentRequest.Content);
            updatedComment.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public async Task DeleteComment_WithValidId_ShouldReturnOkAndDeleteComment()
        {
            // Arrange
            var userId = UserId.userId;
            var testEmail = "text@email.ro";
            var testPassword = "password";

            var hashedPassword = GetHash(testPassword);

            var user = new UserEntity
            {
                Id = userId,
                Email = testEmail,
                Username = "testuser",
                PasswordHash = hashedPassword,
                Role = 0
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var recipeId = Guid.NewGuid();
            var recipe = new RecipeEntity
            {
                Id = recipeId,
                UserId = userId,
                RecipeName = "Test Recipe",
                Category = Category.Appetizer,
                PrepTime = 10,
                Difficulty = Difficulty.Hard,
                Instructions = "Test instructions.................................. ...........................................................",
                Servings = 4,
                CookTime = 15,
                CreatedAt = DateTime.UtcNow
            };
            DbContext.Recipes.Add(recipe);
            await DbContext.SaveChangesAsync();

            var commentId = Guid.NewGuid();
            var comment = new RecipeCommentEntity
            {
                Id = commentId,
                RecipeId = recipeId,
                UserId = userId,
                Content = "Comment to delete",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            DbContext.RecipeComments.Add(comment);
            await DbContext.SaveChangesAsync();

            // Act
            var response = await HttpClient.DeleteAsync($"api/Comment/{commentId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var deletedComment = DbContext.RecipeComments.FirstOrDefault(c => c.Id == commentId);
            deletedComment.Should().BeNull();
        }

        private static string GetHash(string password)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }
    }
}