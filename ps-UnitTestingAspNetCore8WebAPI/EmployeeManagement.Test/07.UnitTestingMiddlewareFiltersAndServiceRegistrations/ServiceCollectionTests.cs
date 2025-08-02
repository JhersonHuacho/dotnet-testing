using EmployeeManagement.DataAccess.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Test._07.UnitTestingMiddlewareFiltersAndServiceRegistrations
{
	public class ServiceCollectionTests
	{
		[Fact]
		public void RegisterDataServices_Execute_DataServicesAreRegistered()
		{
			// Arrange
			var services = new ServiceCollection();
			var configuration = new ConfigurationBuilder()
				.AddInMemoryCollection(new Dictionary<string, string>
				{
					{ "ConnectionStrings:EmployeeManagementDB", "AnyValueWillDo" }
				})
				.Build();

			// Act
			services.RegisterDataServices(configuration);
			var serviceProvider = services.BuildServiceProvider();

			// Assert
			Assert.NotNull(serviceProvider.GetService<IEmployeeManagementRepository>());
			Assert.IsType<EmployeeManagementRepository>(serviceProvider.GetService<IEmployeeManagementRepository>());			
		}
	}
}
