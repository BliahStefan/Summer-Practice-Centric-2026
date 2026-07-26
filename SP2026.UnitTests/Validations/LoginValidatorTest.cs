using FluentValidation.TestHelper;
using SP2026.Business.Models.Auth;
using SP2026.WebApi.Validations;
using Xunit;

namespace SP2026.UnitTest.Validations
{
    public class LoginValidatorTest
    {
        private readonly LoginValidator _sut;

        public LoginValidatorTest()
        {
            _sut = new LoginValidator();
        }

        private LoginRequest GetValidRequest()
        {
            return new LoginRequest
            {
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

        [Theory]
        [InlineData("pass word")]
        [InlineData("pass<word>")]
        [InlineData("password~")]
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