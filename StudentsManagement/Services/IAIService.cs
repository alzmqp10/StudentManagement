namespace StudentsManagement.Services;

public interface IAIService
{
    Task<string> GenerateResponseAsync(string prompt);
}
