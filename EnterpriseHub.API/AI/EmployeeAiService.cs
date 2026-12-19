
using EnterpriseHub.API.Data;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.API.AI;

public class EmployeeAiService
{
    private readonly EnterpriseHubDbContext _context;
    private readonly GeminiService _gemini;

    public EmployeeAiService(
        EnterpriseHubDbContext context,
        GeminiService gemini)
    {
        _context = context;
        _gemini = gemini;
    }

    public async Task<string> AskAboutDepartmentAsync(
        string departmentName,
        CancellationToken cancellationToken = default)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .Where(d => d.Name == departmentName)
            .Select(d => new
            {
                d.Name,
                EmployeeCount = d.Employees.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (department is null)
            return $"Department '{departmentName}' was not found.";

        var prompt = $"""
            You are an employee management assistant.

            Answer using only the facts below.
            Do not invent employee information.

            Department: {department.Name}
            Employee count: {department.EmployeeCount}

            User question:
            How many employees work in {department.Name}?

            Answer in one clear sentence.
            """;

        return await _gemini.AskAsync(
            prompt,
            cancellationToken);
    }
}
