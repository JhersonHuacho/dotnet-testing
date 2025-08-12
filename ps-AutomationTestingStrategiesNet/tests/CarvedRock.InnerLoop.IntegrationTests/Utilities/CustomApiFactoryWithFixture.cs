using CarvedRock.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;

namespace CarvedRock.InnerLoop.IntegrationTests.Utilities;

public class CustomApiFactoryWithFixture : WebApplicationFactory<Program>
{
	private readonly SharedFixture _fixture;	

	public CustomApiFactoryWithFixture(SharedFixture fixture)
	{
		_fixture = fixture;
	}

	public SharedFixture SharedFixture => _fixture;

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder.UseEnvironment("innerloop-test");

		builder.ConfigureTestServices(services => services
			.AddAuthentication(TestAuthHandler.SchemeName)
			.AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { }));

		builder.ConfigureServices(services =>
		{
			var dbContextDescriptor = services.SingleOrDefault(
				d => d.ServiceType == typeof(DbContextOptions<LocalContext>));
			services.Remove(dbContextDescriptor!);

			// add back the container-based dbContext
			services.AddDbContext<LocalContext>(options =>
			{
				options.UseSqlite($"Data Source={SharedFixture.DatabaseName}");
				options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
			});
		});
	}
}
