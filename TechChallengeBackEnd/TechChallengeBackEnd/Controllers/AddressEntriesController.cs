using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Interfaces.Services;

namespace TechChallengeBackEnd.Controllers;

[ApiController]
[Route("api/address-entries")]
public sealed class AddressEntriesController : ControllerBase
{
    private readonly IAddressEntryService _addressEntryService;
    private readonly IValidator<CreateAddressEntryRequest> _createValidator;
    private readonly IValidator<UpdateAddressEntryRequest> _updateValidator;
    private readonly IValidator<GetAddressEntriesRequest> _getPagedValidator;

    public AddressEntriesController(
        IAddressEntryService addressEntryService,
        IValidator<CreateAddressEntryRequest> createValidator,
        IValidator<UpdateAddressEntryRequest> updateValidator,
        IValidator<GetAddressEntriesRequest> getPagedValidator)
    {
        _addressEntryService = addressEntryService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _getPagedValidator = getPagedValidator;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPaged(
        [FromQuery] GetAddressEntriesRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _getPagedValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(CreateValidationProblemDetails(validationResult));
        }

        var result = await _addressEntryService.GetPagedAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _addressEntryService.GetByIdAsync(id, cancellationToken);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "AddressEditors")]
    public async Task<IActionResult> Create(
        [FromBody] CreateAddressEntryRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(CreateValidationProblemDetails(validationResult));
        }

        var createdEntry = await _addressEntryService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdEntry.Id },
            createdEntry);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AddressEditors")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateAddressEntryRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(CreateValidationProblemDetails(validationResult));
        }

        var updated = await _addressEntryService.UpdateAsync(id, request, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AddressEditors")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _addressEntryService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    private static ValidationProblemDetails CreateValidationProblemDetails(ValidationResult validationResult)
    {
        var errors = validationResult.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(x => x.ErrorMessage).ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred."
        };
    }
}
