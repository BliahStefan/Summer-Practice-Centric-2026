using FluentValidation.TestHelper;
using SP2026.Business.Models.Auth;
using SP2026.WebApi.Validations;
using Xunit;

namespace SP2026.UnitTest.Validations
{
    public class RegisterValidatorTest
    {
        private readonly RegisterValidator _sut;

        public RegisterValidatorTest()
        {
            _sut = new RegisterValidator();
        }

        private RegisterRequest GetValidRequest()
        {
            return new RegisterRequest
            {
                Username = "ValidUser123!",
                Email = "test.email@domain.com",
                Password = "ValidPassword123!"
            };
        }

        [Fact]
        public void When_RequestIsValid_Expect_NotHavingValidationErrors()
        {
            var request = GetValidRequest();

            var result = _sut.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void When_UsernameIsEmpty_Expect_HavingValidationError(string username)
        {
            var request = GetValidRequest();
            request.Username = username;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Username)
                  .WithErrorMessage("Username is required.");
        }

        [Theory]
        [InlineData("ab")]
        [InlineData("thisusernameiswaytoolong")]
        public void When_UsernameIsInvalidLength_Expect_HavingValidationError(string username)
        {
            var request = GetValidRequest();
            request.Username = username;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Username)
                  .WithErrorMessage("Username must be between 3 and 20 characters.");
        }

        [Theory]
        [InlineData("user name")]
        [InlineData("user<name>")]
        [InlineData("user~name")]
        public void When_UsernameHasInvalidCharacters_Expect_HavingValidationError(string username)
        {
            var request = GetValidRequest();
            request.Username = username;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Username)
                  .WithErrorMessage("Username contains invalid characters.");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void When_EmailIsEmpty_Expect_HavingValidationError(string email)
        {
            var request = GetValidRequest();
            request.Email = email;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Email)
                  .WithErrorMessage("Email address is required.");
        }

        [Theory]
        [InlineData("invalidemail")]
        [InlineData("test@")]
        [InlineData("@domain.com")]
        public void When_EmailIsInvalidFormat_Expect_HavingValidationError(string email)
        {
            var request = GetValidRequest();
            request.Email = email;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Email)
                  .WithErrorMessage("Invalid email format.");
        }

        [Theory]
        [InlineData("test-email@test.com")]
        [InlineData("test+email@test.com")]
        public void When_EmailHasInvalidCharacters_Expect_HavingValidationError(string email)
        {
            var request = GetValidRequest();
            request.Email = email;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Email)
                  .WithErrorMessage("Email contains invalid characters.");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void When_PasswordIsEmpty_Expect_HavingValidationError(string password)
        {
            var request = GetValidRequest();
            request.Password = password;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Password)
                  .WithErrorMessage("Password is required.");
        }

        [Fact]
        public void When_PasswordIsTooShort_Expect_HavingValidationError()
        {
            var request = GetValidRequest();
            request.Password = "short123!";

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Password)
                  .WithErrorMessage("Password must be at least 10 characters long.");
        }

        [Theory]
        [InlineData("pass word123")]
        [InlineData("pass<word>12")]
        [InlineData("password~123")]
        public void When_PasswordHasInvalidCharacters_Expect_HavingValidationError(string password)
        {
            var request = GetValidRequest();
            request.Password = password;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Password)
                  .WithErrorMessage("Password contains invalid characters.");
        }
    }
}