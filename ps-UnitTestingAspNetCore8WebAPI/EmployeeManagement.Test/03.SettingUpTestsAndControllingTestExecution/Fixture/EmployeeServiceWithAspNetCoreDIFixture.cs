using EmployeeManagement.Business;
using EmployeeManagement.DataAccess.Services;
using EmployeeManagement.Services.Test._03.SettingUpTestsAndControllingTestExecution.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Test._03.SettingUpTestsAndControllingTestExecution.Fixture;

public class EmployeeServiceWithAspNetCoreDIFixture : IDisposable
{
	private readonly ServiceProvider _serviceProvider;
	public IEmployeeManagementRepository EmployeeManagementTestDataRepository
	{
		get
		{
			return _serviceProvider.GetRequiredService<IEmployeeManagementRepository>();
			//return _serviceProvider.GetService<IEmployeeManagementRepository>();
		}
	}
	public IEmployeeService EmployeeService
	{
		get
		{
			return _serviceProvider.GetRequiredService<IEmployeeService>();
			//return _serviceProvider.GetService<IEmployeeService>();
		}
	}
	public EmployeeServiceWithAspNetCoreDIFixture()
	{
		var services = new ServiceCollection();
		services.AddScoped<EmployeeFactory>();
		services.AddScoped<IEmployeeManagementRepository, EmployeeManagementTestDataRepository>();
		services.AddScoped<IEmployeeService, EmployeeService>();

		// build the service provider
		_serviceProvider = services.BuildServiceProvider();
	}
	public void Dispose()
	{
		// clean up the setup code, if required
	}
}
