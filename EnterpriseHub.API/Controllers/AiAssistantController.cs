
using EnterpriseHub.API.AI;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace EnterpriseHub.API.Controllers;

[ApiController]
[Route("api/ai")]
public class AiAssistantController : ControllerBase
{
    private readonly GeminiService _geminiService;
    private readonly EmployeeAiService _employeeAiService;

    public AiAssistantController(GeminiService geminiService, EmployeeAiService employeeAiService)
    {
        _geminiService = geminiService;
        _employeeAiService = employeeAiService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask(
        [FromBody] AiQuestionRequest request,
        CancellationToken cancellationToken)
    {
        var answer = await _geminiService.AskAsync(
            request.Question,
            cancellationToken);

        return Ok(new AiQuestionResponse(answer));
    }

    [HttpPost("department")]
    public async Task<IActionResult> AskAboutDepartment(
        [FromBody] DepartmentQuestionRequest request,
        CancellationToken cancellationToken)
    {
        var answer = await _employeeAiService
            .AskAboutDepartmentAsync(
                request.DepartmentName,
                cancellationToken);

        return Ok(new AiQuestionResponse(answer));
    }

}

public record AiQuestionRequest(
    [Required]
    [MinLength(3)]
    string Question);

public record AiQuestionResponse(string Answer);

public record DepartmentQuestionRequest(
    [Required]
    [MinLength(1)]
    string DepartmentName);