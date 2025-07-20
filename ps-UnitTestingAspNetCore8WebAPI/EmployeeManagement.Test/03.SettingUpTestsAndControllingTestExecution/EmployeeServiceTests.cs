using EmployeeManagement.Business;
using EmployeeManagement.Business.EventArguments;
using EmployeeManagement.Business.Exceptions;
using EmployeeManagement.DataAccess.Entities;
using EmployeeManagement.Services.Test._03.SettingUpTestsAndControllingTestExecution.Services;

namespace EmployeeManagement.Test._03.SettingUpTestsAndControllingTestExecution;

public class EmployeeServiceTests
{
	[Fact]
	public void CreateInternalEmployee_InternalEmployeeCreated_MustHaveAttendedFirstObligatoryCourse_WithObject()
	{
		// Arrange
		var employeeManagementTestDataRepository = 
			new EmployeeManagementTestDataRepository();

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository, 
			new EmployeeFactory());

		var obligatoryCourse = employeeManagementTestDataRepository
			.GetCourses(Guid.Parse("37e03ca7-c730-4351-834c-b66f280cdb01"));

		// Act
		var internalEmployee = employeeService
			.CreateInternalEmployee("Brroklyn", "Cannon");
		// Assert
		Assert.Contains(
			obligatoryCourse, 
			(ISet<List<DataAccess.Entities.Course>>)internalEmployee.AttendedCourses);
	}

	[Fact]
	public void CreateInternalEmployee_InternalEmployeeCreated_MustHaveAttendedFirstObligatoryCourse_WithPredicate()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			new EmployeeFactory());

		// Act
		var internalEmployee = employeeService
			.CreateInternalEmployee("Brroklyn", "Cannon");

		// Assert
		Assert.Contains(
			internalEmployee.AttendedCourses, 
			course => course.Id == Guid.Parse("37e03ca7-c730-4351-834c-b66f280cdb01"));
	}

	[Fact]
	public void CreateInternalEmployee_InternalEmployeeCreated_MustHaveAttendedSecondObligatoryCourse_WithPredicate()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			new EmployeeFactory());

		// Act
		var internalEmployee = employeeService
			.CreateInternalEmployee("Brroklyn", "Cannon");

		// Assert
		Assert.Contains(
			internalEmployee.AttendedCourses,
			course => course.Id == Guid.Parse("1fd115cf-f44c-4982-86bc-a8fe2e4ff83e"));
	}

	[Fact]
	public void CreateInternalEmployee_InternalEmployeeCreated_AttendedCoursesMustMatchObligatoryCourses()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			new EmployeeFactory());

		var obligatoryCourses = employeeManagementTestDataRepository
			.GetCourses(			
				Guid.Parse("37e03ca7-c730-4351-834c-b66f280cdb01"),
				Guid.Parse("1fd115cf-f44c-4982-86bc-a8fe2e4ff83e")
			);

		// Act
		var internalEmployee = employeeService
			.CreateInternalEmployee("Brroklyn", "Cannon");

		// Assert
		Assert.Equal(obligatoryCourses, internalEmployee.AttendedCourses);
		Assert.Equal(
			obligatoryCourses.Count, 
			internalEmployee.AttendedCourses.Count);
	}

	[Fact]
	public void CreateInternalEmployee_InternalEmployeeCreated_AttendedCoursesMustNotBeNew()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			new EmployeeFactory());
		
		// Act		
		var internalEmployee = employeeService
			.CreateInternalEmployee("Brroklyn", "Cannon");

		// Assert
		foreach (var course in internalEmployee.AttendedCourses)
		{
			Assert.False(course.IsNew);
		}

		Assert.All(
			internalEmployee.AttendedCourses, 
			course => Assert.False(course.IsNew));

		Assert.NotSame(
			internalEmployee.AttendedCourses, 
			new List<DataAccess.Entities.Course>());
		Assert.NotEmpty(internalEmployee.AttendedCourses);
		Assert.NotNull(internalEmployee.AttendedCourses);
		Assert.IsType<HashSet<DataAccess.Entities.Course>>(
			internalEmployee.AttendedCourses);
	}

	[Fact]
	public async Task CreateInternalEmployee_InternalEmployeeCreated_AttendedCoursesMustMatchObligatoryCourses_Async()
	{
		// Arrange
		var employeeManagementTestDataRepository = new EmployeeManagementTestDataRepository();
		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository, 
			new EmployeeFactory());
		var obligatoryCourses = await employeeManagementTestDataRepository
			.GetCoursesAsync(
				Guid.Parse("37e03ca7-c730-4351-834c-b66f280cdb01"),
				Guid.Parse("1fd115cf-f44c-4982-86bc-a8fe2e4ff83e"));

		// Act
		var internalEmployee = await employeeService
			.CreateInternalEmployeeAsync("Brooklyn", "Cannon");

		// Assert
		Assert.Equal(obligatoryCourses, internalEmployee.AttendedCourses);
	}

	[Fact]
	public async Task GiveRaise_RaiseBelowMinimunGiven_EmployeeInvalidRaiseExceptionMustBeThrown()
	{
		// Arrange
		var employeeManagementTestDataRepository = new EmployeeManagementTestDataRepository();
		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository, 
			new EmployeeFactory());
		var internalEmployee = new InternalEmployee("Brooklyn", "Cannon", 5, 3000, false, 1);
		
		// Act & Assert
		await Assert.ThrowsAsync<EmployeeInvalidRaiseException>(
			async () => await employeeService.GiveRaiseAsync(internalEmployee, 50));
	}

	[Fact(Skip = "Skipping this one for demo reasons.")]
	public void GiveRaise_RaiseBelowMinimunGiven_EmployeeInvalidRaiseExceptionMustBeThrown_Mistake()
	{
		// ESTO ES UN ERROR, NO DEBERÍA SER ASÍ
		// Esto es un error, no debería ser así, pero lo dejo para que veas cómo NO se debe hacer.
		// Arrange
		var employeeManagementTestDataRepository = new EmployeeManagementTestDataRepository();
		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			new EmployeeFactory());
		var internalEmployee = new InternalEmployee("Brooklyn", "Cannon", 5, 3000, false, 1);

		// Act & Assert
		Assert.ThrowsAsync<EmployeeInvalidRaiseException>(
			async () => await employeeService.GiveRaiseAsync(internalEmployee, 50));
	}

	[Fact]
	public void NotifyOfAbsence_EmployeeIsAbsent_OnEmployeeIsAdsentMustBeTriggered()
	{
		// Arrange
		var employeeManagementTestDataRepository = new EmployeeManagementTestDataRepository();
		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository, 
			new EmployeeFactory());

		var internalEmployee = new InternalEmployee(
			"Brooklyn", "Cannon", 5, 3000, false, 1);

		bool eventTriggered = false;
		employeeService.EmployeeIsAbsent += (sender, args) => eventTriggered = true;
		// Act
		employeeService.NotifyOfAbsence(internalEmployee);
		// Assert
		Assert.True(eventTriggered);

		// Act & Assert
		Assert.Raises<EmployeeIsAbsentEventArgs>(
			handler => employeeService.EmployeeIsAbsent += handler,
			handler => employeeService.EmployeeIsAbsent -= handler,
			() => employeeService.NotifyOfAbsence(internalEmployee));
	}	
}
