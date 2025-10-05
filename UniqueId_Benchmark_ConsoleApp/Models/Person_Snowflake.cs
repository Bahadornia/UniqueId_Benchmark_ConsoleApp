namespace UniqueId_Benchmark_ConsoleApp.Models;

public class Person_Snowflake
{
    public long Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Gender { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public DateTime BirthDate { get; set; }
}


