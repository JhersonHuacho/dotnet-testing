using EmployeeManagement.Business;
using EmployeeManagement.DataAccess.Entities;

namespace EmployeeManagement.Test._03.SettingUpTestsAndControllingTestExecution;

public class EmployeeFactorySharingContextWithTheConstructorAndDisposeTests : IDisposable
{
	private EmployeeFactory _employeeFactory;

	public EmployeeFactorySharingContextWithTheConstructorAndDisposeTests()
	{
		_employeeFactory = new EmployeeFactory();
	}

	public void Dispose()
	{
		// clean up resources if necessary
	}

	[Fact]
	public void CreateEmployee_ConstructInternalEmployee_SalaryMustBe2500()
	{		
		var employee = (InternalEmployee)_employeeFactory
			.CreateEmployee("John", "Doe");

		Assert.Equal(2500, employee.Salary);
	}

	[Fact]
	public void CreateEmployee_ConstructInternalEmployee_SalaryMustBeBetween2500And3500()
	{
		// Arrange		

		// Act
		var employee = (InternalEmployee)_employeeFactory
			.CreateEmployee("John", "Doe");

		// Assert
		Assert.True(employee.Salary >= 2500 && employee.Salary <= 3500, "Salary not in acceptable range.");
		Assert.InRange(employee.Salary, 2500, 3500);
	}

	[Fact]
	public void CreateEmployee_ConstructInternalEmployee_SalaryMustBe2500_PrecisionExample()
	{
		// Arrange		

		// Act
		var employee = (InternalEmployee)_employeeFactory
			.CreateEmployee("John", "Doe");
		employee.Salary = 2500.123m; // Set salary to decimal with two decimal places

		// Assert
		Assert.Equal(2500.00m, employee.Salary);
		Assert.Equal(2500, employee.Salary);
		Assert.Equal(2500, employee.Salary, precision: 0);
		Assert.Equal(2500L, employee.Salary);
		Assert.Equal(2500u, employee.Salary);
		Assert.Equal(2500ul, employee.Salary);
	}
	[Fact]
	public void CreateEmployee_IsExternalIsTrue_ReturnTypeMustBeExternalEmployee()
	{
		// Arrange
		
		// Act
		var employee = _employeeFactory
			.CreateEmployee("John", "Doe", "Some Company", true);
		// Assert
		Assert.IsType<ExternalEmployee>(employee);
		Assert.IsAssignableFrom<Employee>(employee);
	}	
}
