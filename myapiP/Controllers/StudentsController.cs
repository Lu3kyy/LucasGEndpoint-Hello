using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace myapiP.Controllers;

public class NameRequest
{
    public string Name { get; set; } = string.Empty; // Name to greet
}


[ApiController] // Marks this class as an API controller
[Route("api/[controller]")] // Route pattern for the controller
public class StudentsController : ControllerBase // Inherits from ControllerBase for API functionality
{
    [HttpPost("SayHello")] // POST endpoint at api/Students/SayHello
    public ActionResult<string> SayHello([FromBody] NameRequest request) // Accepts a NameRequest object from the request body
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Name)) // Validate input
            return BadRequest("Name is required."); // Return 400 Bad Request if validation fails
        return Ok($"Hello {request.Name}!"); // Return 200 OK with greeting message
    }
}


