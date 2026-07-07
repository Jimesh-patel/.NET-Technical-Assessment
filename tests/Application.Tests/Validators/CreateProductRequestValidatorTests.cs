using Application.DTOs.Products;
using Application.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.Tests.Validators;

public class CreateProductRequestValidatorTests
{
    private readonly CreateProductRequestValidator _validator;

    public CreateProductRequestValidatorTests()
    {
        _validator = new CreateProductRequestValidator();
    }

    [Fact]
    public void Validate_WithValidProductName_ShouldNotHaveError()
    {
        var request = new CreateProductRequest { ProductName = "Valid Product" };
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyProductName_ShouldHaveError()
    {
        var request = new CreateProductRequest { ProductName = "" };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.ProductName);
    }

    [Fact]
    public void Validate_WithTooLongProductName_ShouldHaveError()
    {
        var request = new CreateProductRequest { ProductName = new string('A', 256) };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.ProductName);
    }

    [Fact]
    public void Validate_WithMaxLengthProductName_ShouldNotHaveError()
    {
        var request = new CreateProductRequest { ProductName = new string('A', 255) };
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
