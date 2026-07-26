using System;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using FluentAssertions;
using Xunit;
using SP2026.Business.Models.Auth;
using SP2026.Infrastructure.Entities;

namespace SP2026.IntegrationTests
{
    public class AuthControllerTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task Register_WithValidData_ShouldReturnOkAndSaveUser()
        {
            // Arrange
            var registerRequest = new RegisterRequest
            {
                Email = "john.doe@email.com",
                Username = "johndoe",
                Password = "SecurePassword123!"
            };

            // Act
            var response = await HttpClient.PostAsJsonAsync("api/Auth/register", registerRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            authResponse.Should().NotBeNull();
            authResponse!.AccessToken.Should().NotBeNullOrEmpty();

            var savedUser = DbContext.Users.FirstOrDefault(u => u.Email == registerRequest.Email);
            savedUser.Should().NotBeNull();
            savedUser!.Username.Should().Be(registerRequest.Username);
            savedUser.Email.Should().Be(registerRequest.Email);
        }

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnOkAndAccessToken()
        {
            // Arrange
            var testEmail = "test.user@email.com";
            var testPassword = "password";
            var testUsername = "testuser";
            var hashedPassword = GetHash(testPassword);

            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = testEmail,
                Username = testUsername,
                PasswordHash = hashedPassword,
                Role = 0
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var loginRequest = new LoginRequest
            {
                Email = testEmail,
                Password = testPassword
            };

            // Act
            var response = await HttpClient.PostAsJsonAsync("api/Auth/login", loginRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            authResponse.Should().NotBeNull();
            authResponse!.AccessToken.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
        {
            // Arrange
            var testEmail = "test.user@email.com";
            var testPassword = "password";
            var testUsername = "testuser";
            var hashedPassword = GetHash(testPassword);

            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = testEmail,
                Username = testUsername,
                PasswordHash = hashedPassword,
                Role = 0
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var loginRequest = new LoginRequest
            {
                Email = testEmail,
                Password = "wrongpassword"
            };

            // Act
            var response = await HttpClient.PostAsJsonAsync("api/Auth/login", loginRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Logout_WithValidUsername_ShouldReturnOkAndTrue()
        {
            // Arrange
            var testEmail = "test.user@email.com";
            var testPassword = "password";
            var testUsername = "testuser";
            var hashedPassword = GetHash(testPassword);

            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = testEmail,
                Username = testUsername,
                PasswordHash = hashedPassword,
                Role = 0
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var loginRequest = new LoginRequest
            {
                Email = testEmail,
                Password = testPassword
            };

            var loginResponse = await HttpClient.PostAsJsonAsync("api/Auth/login", loginRequest);
            loginResponse.IsSuccessStatusCode.Should().BeTrue();

            var authResponse = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
            var token = authResponse?.AccessToken;
            token.Should().NotBeNullOrEmpty();

            // Seteaza Authorization header
            HttpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await HttpClient.PostAsJsonAsync($"api/Auth/logout?username={testUsername}", (object?)null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = await response.Content.ReadFromJsonAsync<bool>();
            result.Should().BeTrue();
        }

        [Fact]
        public async Task RegisterLoginLogout_CompleteFlow_ShouldSucceed()
        {
            // Arrange - Register
            var registerRequest = new RegisterRequest
            {
                Email = "jane.smith@email.com",
                Username = "janesmith",
                Password = "SecurePassword456!"
            };

            // Act - Register
            var registerResponse = await HttpClient.PostAsJsonAsync("api/Auth/register", registerRequest);

            // Assert - Register
            registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var registerAuthResponse = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
            registerAuthResponse.Should().NotBeNull();
            registerAuthResponse!.AccessToken.Should().NotBeNullOrEmpty();

            // Act - Login
            var loginRequest = new LoginRequest
            {
                Email = registerRequest.Email,
                Password = registerRequest.Password
            };
            var loginResponse = await HttpClient.PostAsJsonAsync("api/Auth/login", loginRequest);

            // Assert - Login
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var loginAuthResponse = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
            loginAuthResponse.Should().NotBeNull();
            loginAuthResponse!.AccessToken.Should().NotBeNullOrEmpty();

            // Setup authorization header
            HttpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginAuthResponse.AccessToken);

            // Act - Logout
            var logoutResponse = await HttpClient.PostAsJsonAsync($"api/Auth/logout?username={registerRequest.Username}", (object?)null);

            // Assert - Logout
            logoutResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var logoutResult = await logoutResponse.Content.ReadFromJsonAsync<bool>();
            logoutResult.Should().BeTrue();
        }

        private static string GetHash(string password)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }
    }
}