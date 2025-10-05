using BenchmarkDotNet.Attributes;
using EFCore.BulkExtensions;
using ExcelDataReader;
using SnowflakeGenerator;
using System.Data;
using System.Text;
using UniqueId_Benchmark_ConsoleApp.Data;
using UniqueId_Benchmark_ConsoleApp.Models;

public class BenchmarkClass
{
    private readonly AppDbContext _dbContext;
    private readonly ISnowFlakeService _snowflakeService;


    public BenchmarkClass(AppDbContext dbContext, ISnowFlakeService snowflakeService)
    {
        _dbContext = dbContext;
        _snowflakeService = snowflakeService;
    }

    public BenchmarkClass()
    {
    }

    [Benchmark]
    public async Task SnowFlake()
    {
        var context = new AppDbContext();
        Settings settings = new()
        {
            MachineID = 1,
            CustomEpoch = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero)
        };

        Snowflake snowflake = new Snowflake(settings);
        try
        {

            var filePath = "MOCK_DATA.xlsx";
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
            var data = await ReadExcelFileAsync(stream);
            var dataTable = data.Tables[0];

            var rows = dataTable.AsEnumerable().Select(row =>

                new Person_Snowflake
                {
                    FirstName = row.Field<string>("first_name"),
                    LastName = row.Field<string>("last_name"),
                    Email = row.Field<string>("email"),
                    PhoneNumber = row.Field<string>("phoneNumber"),
                    BirthDate = row.Field<DateTime>("BirthDate"),
                    Gender = row.Field<string>("gender")

                }).Select(row =>
                {
                    var id = snowflake.NextID();
                    row.Id = id;
                    return row;
                });

            await context.BulkInsertAsync(rows);
        }
        catch (Exception ex)
        {

            throw;
        }

    }

    [Benchmark]
    public async Task GuidV7()
    {
        var context = new AppDbContext();
        try
        {

            var filePath = "MOCK_DATA.xlsx";
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
            var data = await ReadExcelFileAsync(stream);
            var dataTable = data.Tables[0];

            var rows = dataTable.AsEnumerable().Select(row =>

                new Person_GuidV7
                {
                    FirstName = row.Field<string>("first_name"),
                    LastName = row.Field<string>("last_name"),
                    Email = row.Field<string>("email"),
                    PhoneNumber = row.Field<string>("phoneNumber"),
                    BirthDate = row.Field<DateTime>("BirthDate"),
                    Gender = row.Field<string>("gender")

                }).Select(row =>
                {
                    var id = Guid.CreateVersion7();
                    row.Id = id;
                    return row;
                });

            await context.BulkInsertAsync(rows);
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    [Benchmark]
    public async Task ULID()
    {
        var context = new AppDbContext();
        try
        {

            var filePath = "MOCK_DATA.xlsx";
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
            var data = await ReadExcelFileAsync(stream);
            var dataTable = data.Tables[0];

            var rows = dataTable.AsEnumerable().Select(row =>

                new Person_ULID
                {
                    FirstName = row.Field<string>("first_name"),
                    LastName = row.Field<string>("last_name"),
                    Email = row.Field<string>("email"),
                    PhoneNumber = row.Field<string>("phoneNumber"),
                    BirthDate = row.Field<DateTime>("BirthDate"),
                    Gender = row.Field<string>("gender")

                }).Select(row =>
            {
                var id = Ulid.NewUlid();
                row.Id = id;
                return row;
            });

            await context.BulkInsertAsync(rows);
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    private static async Task<DataSet> ReadExcelFileAsync(Stream fileStream)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        using (var reader = ExcelReaderFactory.CreateReader(fileStream))
        {
            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
            {
                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                {
                    UseHeaderRow = true
                }
            });

            return result;
        }
    }
}

