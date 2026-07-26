using FluentValidation.TestHelper;
using SP2026.Business.Models.Auth;
using SP2026.Business.Validations;
using System;
using Xunit;

namespace SP2026.UnitTest.Validations
{
    public class UpdateUserValidatorTest
    {
        private readonly UpdateUserValidator _sut;

        public UpdateUserValidatorTest()
        {
            _sut = new UpdateUserValidator();
        }

        private UpdateUserRequest GetValidRequest()
        {
            return new UpdateUserRequest
            {
                UserId = Guid.NewGuid(),
                Username = "ValidUsername"
            };
        }

        [Fact]
        public void When_RequestIsValid_Expect_NotHavingValidationErrors()
        {
            var request = GetValidRequest();

            var result = _sut.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void When_UserIdIsEmpty_Expect_HavingValidationError()
        {
            var request = GetValidRequest();
            request.UserId = Guid.Empty;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.UserId);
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
        [InlineData("ab")] // Too short
        [InlineData("thisusernameiswaytoolong")] // Too long
        public void When_UsernameIsInvalidLength_Expect_HavingValidationError(string username)
        {
            var request = GetValidRequest();
            request.Username = username;

            var result = _sut.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Username)
                  .WithErrorMessage("Username must be between 3 and 20 characters.");
        }
    }
}