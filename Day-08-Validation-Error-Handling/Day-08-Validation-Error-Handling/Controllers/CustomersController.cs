using Day08.ValidationErrorHandling.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Day08.ValidationErrorHandling.Controllers;

[Route("api/v1/customers")]
public sealed class CustomersController : ApiControllerBase
{
    private static readonly List<CustomerDto> Customers = [];
    private static int _nextId = 1;

    [HttpPost]
    public IActionResult Register([FromBody] RegisterCustomerRequest request)
    {
        if (Customers.Any(x => x.MobileNumber == request.MobileNumber))
        {
            var problem = new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Type = "https://httpstatuses.com/409", Title = "Mobile number already registered",
                Status = 409, Detail = "A customer with this mobile number already exists.",
                Instance = HttpContext.Request.Path
            };
            problem.Extensions["code"] = "CUSTOMER_MOBILE_EXISTS";
            problem.Extensions["traceId"] = HttpContext.TraceIdentifier;
            return new ObjectResult(problem) { StatusCode = 409, ContentTypes = { "application/problem+json" } };
        }
        var customer = new CustomerDto(_nextId++, request.Name.Trim(), request.MobileNumber);
        Customers.Add(customer);
        return Created($"/api/v1/customers/{customer.Id}", customer);
    }
}
