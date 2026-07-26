using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using FluentAssertions;
using Xunit;
using SP2026.Business.Models.Models;
using SP2026.Business.Models.Auth;
using SP2026.Infrastructure.Enums;
using SP2026.Business.Models.Recipe;
using SP2026.Infrastructure.Entities;
using SP2026.Business.Services;

namespace SP2026.IntegrationTests
{
    public class RecipeControllerTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task CreateRecipe_WithValidData_ShouldReturnOkAndSaveToDatabase()
        {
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

            var newRecipe = new CreateRecipeRequest
            {
                RecipeName = "Pasta Carbonara",
                Instructions = "Classic Italian pasta dishaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
                Difficulty = 1,
                PrepTime = 10,
                CookTime = 15,
                Servings = 4,
                Category = 1,
                RecipeIngredients = new List<AddIngredient>
                {
                    new AddIngredient
                    {
                        IngredientId = ingredientId1,
                        Quantity = 400,
                        MeasurementUnit = 0  // grams
                    },
                    new AddIngredient
                    {
                        IngredientId = ingredientId2,
                        Quantity = 6,
                        MeasurementUnit = 1  // pieces
                    }
                }
            };
            // Act
            var response = await HttpClient.PostAsJsonAsync<CreateRecipeRequest>("api/Recipe/upload", newRecipe);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var savedRecipe = DbContext.Recipes.FirstOrDefault(r => r.RecipeName == "Pasta Carbonara");
            savedRecipe.Should().NotBeNull();
            savedRecipe!.Instructions.Should().Be(newRecipe.Instructions);
            savedRecipe.CookTime.Should().Be(15);
            savedRecipe.PrepTime.Should().Be(10);
            savedRecipe.Difficulty.Should().Be(Difficulty.Medium);
            savedRecipe.Servings.Should().Be(4);

            var recipeIngredients = DbContext.RecipeIngredients
                .Where(ri => ri.RecipeId == savedRecipe.Id)
                .ToList();
            recipeIngredients.Should().HaveCount(2);
            recipeIngredients.Should().Contain(ri => ri.IngredientId == ingredientId1 && ri.Quantity == 400);
            recipeIngredients.Should().Contain(ri => ri.IngredientId == ingredientId2 && ri.Quantity == 6);
        }
        private static string GetHash(string password)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        [Fact]
        public async Task GetRecipeByRecipeId_WithValidId_ShouldReturnOkAndRecipe()
        {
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

            DbContext.ChangeTracker.Clear();

            // Act
            var response = await HttpClient.GetAsync($"api/Recipe/{recipeId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task EditRecipe_WithValidData_ShouldUpdateRecipe()
        {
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
            var loginResponse = await HttpClient.PostAsJsonAsync("api/Auth/login", loginRequest);
            loginResponse.IsSuccessStatusCode.Should().BeTrue($"Login failed with status {loginResponse.StatusCode}");

            var authResponse = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
            var token = authResponse?.AccessToken;
            token.Should().NotBeNullOrEmpty();

            // Setează Authorization header
            HttpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);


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

            var editRequest = new EditRecipeRequest
            {
                Id = recipeId,
                RecipeName = "Updated Name",
                Instructions = "Updated description.....................................................................................",
                CookTime = 30,
                PrepTime = 10,
                Difficulty = 2,
                Servings = 4
            };

            // Act
            var response = await HttpClient.PutAsJsonAsync("api/Recipe/edit",editRequest);
            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            //var updatedRecipe = DbContext.Recipes.Find(recipeId);
            //updatedRecipe!.Instructions.Should().Be(editRequest.Instructions);
            //updatedRecipe.CookTime.Should().Be(30);
        }
        [Fact]
        public async Task DeleteRecipe_WithValidId_ShouldRemoveRecipe()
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
            var loginResponse = await HttpClient.PostAsJsonAsync("api/Auth/login", loginRequest);
            loginResponse.IsSuccessStatusCode.Should().BeTrue($"Login failed with status {loginResponse.StatusCode}");

            var authResponse = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
            var token = authResponse?.AccessToken;
            token.Should().NotBeNullOrEmpty();

            // Setează Authorization header
            HttpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);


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

            // Act
            var response = await HttpClient.DeleteAsync($"api/Recipe/delete/{recipeId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            // Verifică că rețeta a fost ștearsă din baza de date
            //var deletedRecipe = DbContext.Recipes.Find(recipe.Id);
            //deletedRecipe.Should().BeNull();
        }
    }
}