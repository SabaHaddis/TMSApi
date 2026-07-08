using System.Collections.Concurrent;
public class EnrollmentService : IEnrollmentService
{
    private readonly ConcurrentDictionary<string, EnrollmentRecord> _store = new();

    private readonly ILogger<EnrollmentService> _logger;

    public EnrollmentService(ILogger<EnrollmentService> logger)
    {
        _logger = logger;
    }

    public Task<EnrollmentRecord> EnrollAsync(
        string studentId,
        string courseCode)
    {
        var id = Guid.NewGuid().ToString("N")[..8];

        var record = new EnrollmentRecord(
            id,
            studentId,
            courseCode,
            DateTime.UtcNow);

        _store[id] = record;

        _logger.LogInformation(
            "Enrolled {StudentId} in {CourseCode}",
            studentId,
            courseCode);

        return Task.FromResult(record);
    }

    public Task<EnrollmentRecord?> GetByIdAsync(string id)
    {
        _store.TryGetValue(id, out var record);

        return Task.FromResult(record);
    }

    public Task<IReadOnlyList<EnrollmentRecord>> GetAllAsync()
    {
        IReadOnlyList<EnrollmentRecord> all =
            _store.Values.ToList();

        return Task.FromResult(all);
    }

    public Task<bool> DeleteAsync(string id)
{
    var removed = _store.TryRemove(id, out _);

    return Task.FromResult(removed);
}
}