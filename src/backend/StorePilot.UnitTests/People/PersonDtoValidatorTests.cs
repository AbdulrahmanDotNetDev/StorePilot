using StorePilot.Application.Dtos.People;
using StorePilot.Application.Validators.People;

namespace StorePilot.UnitTests.People;

public sealed class PersonDtoValidatorTests
{
    private readonly CreatePersonDtoValidator _createValidator = new();
    private readonly UpdatePersonDtoValidator _updateValidator = new();

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Validators_WhenNameIsEmptyOrWhitespace_ReturnInvalid(
        string name)
    {
        AssertBothInvalid(name, null, null, null);
    }

    [Fact]
    public void Validators_WhenNameExceeds100Characters_ReturnInvalid()
    {
        AssertBothInvalid(new string('A', 101), null, null, null);
    }

    [Fact]
    public void Validators_WhenOptionalFieldsExceedTheirLimits_ReturnInvalid()
    {
        AssertBothInvalid(
            "أحمد",
            new string('1', 21),
            null,
            null);

        AssertBothInvalid(
            "أحمد",
            null,
            new string('A', 251),
            null);

        AssertBothInvalid(
            "أحمد",
            null,
            null,
            new string('A', 501));
    }

    [Fact]
    public void Validators_WhenFieldsAreAtTheirMaximumLengths_ReturnValid()
    {
        AssertBothValid(
            new string('N', 100),
            new string('1', 20),
            new string('A', 250),
            new string('B', 500));
    }

    [Fact]
    public void Validators_WhenOptionalFieldsAreNull_ReturnValid()
    {
        AssertBothValid("أحمد محمد", null, null, null);
    }

    [Fact]
    public void Validators_WhenOptionalFieldsContainOnlyWhitespace_ReturnValid()
    {
        AssertBothValid("أحمد محمد", "   ", "   ", "   ");
    }

    private void AssertBothInvalid(
        string name,
        string? phone,
        string? address,
        string? notes)
    {
        var createResult = _createValidator.Validate(
            new CreatePersonDto(name, phone, address, notes));

        var updateResult = _updateValidator.Validate(
            new UpdatePersonDto(name, phone, address, notes));

        Assert.False(createResult.IsValid);
        Assert.False(updateResult.IsValid);
    }

    private void AssertBothValid(
        string name,
        string? phone,
        string? address,
        string? notes)
    {
        var createResult = _createValidator.Validate(
            new CreatePersonDto(name, phone, address, notes));

        var updateResult = _updateValidator.Validate(
            new UpdatePersonDto(name, phone, address, notes));

        Assert.True(
            createResult.IsValid,
            string.Join(Environment.NewLine, createResult.Errors));

        Assert.True(
            updateResult.IsValid,
            string.Join(Environment.NewLine, updateResult.Errors));
    }
}
