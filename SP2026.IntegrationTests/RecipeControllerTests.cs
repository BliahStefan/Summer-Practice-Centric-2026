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
            var userId = Guid.NewGuid();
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

            //var loginRequest = new LoginRequest
            //{
            //    Email = testEmail,
            //    Password = testPassword,
            //};

            //var loginRespone = await HttpClient.PostAsJsonAsync("api/Auth/login", loginRequest);
            //loginRespone.IsSuccessStatusCode.Should().BeTrue($"Login response with status {loginRespone.StatusCode}");

            //var authResponse = await loginRespone.Content.ReadFromJsonAsync<AuthResponse>();
            //authResponse.Should().NotBeNull("AuthResponse is null");
            //var token = authResponse?.AccessToken;
            //token.Should().NotBeNullOrEmpty("Token is empty");

            //HttpClient.DefaultRequestHeaders.Authorization =
            //    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            // Arrange
            var ingredientId1 = Guid.NewGuid();
            var ingredientId2 = Guid.NewGuid();

            // Crează ingrediente în baza de date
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

            // Verifică că datele au fost salvate în baza de date
            var savedRecipe = DbContext.Recipes.FirstOrDefault(r => r.RecipeName == "Pasta Carbonara");
            savedRecipe.Should().NotBeNull();
            savedRecipe!.Instructions.Should().Be("Classic Italian pasta dish");
            savedRecipe.CookTime.Should().Be(15);
            savedRecipe.PrepTime.Should().Be(10);
            savedRecipe.Difficulty.Should().Be(Difficulty.Medium);
            savedRecipe.Servings.Should().Be(4);

            // Verifică ingredientele asociate rețetei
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
    }
}