using EmployeeManagement.Business;
using EmployeeManagement.DataAccess.Entities;
using EmployeeManagement.Test._04.WorkingWithDataDrivenTests.Fixture;
using EmployeeManagement.Test._04.WorkingWithDataDrivenTests.Services;
using EmployeeManagement.Test._04.WorkingWithDataDrivenTests.TestData;

namespace EmployeeManagement.Test._04.WorkingWithDataDrivenTests;

public class DataDrivenEmployeeServiceWithExternalFileDataTests
	: IClassFixture<EmployeeServiceFixture>
{
	private readonly EmployeeServiceFixture _employeeServiceFixture;

	public DataDrivenEmployeeServiceWithExternalFileDataTests(
		EmployeeServiceFixture employeeServiceFixture)
	{
		_employeeServiceFixture = employeeServiceFixture;
	}

	[Theory]
	[InlineData("37e03ca7-c730-4351-834c-b66f280cdb01")]
	[InlineData("1fd115cf-f44c-4982-86bc-a8fe2e4ff83e")]
	public void CreateInternalEmployee_InternalEmployeeCreated_MustHaveAttendedSecondObligatoryCourse(
		Guid courseId)
	{
		// Arrange

		// Act
		var internalEmployee = _employeeServiceFixture.EmployeeService
			.CreateInternalEmployee("Brroklyn", "Cannon");

		// Assert
		Assert.Contains(
			internalEmployee.AttendedCourses,
			course => course.Id == courseId);
	}

	[Fact]
	public async Task GiveRaise_MinimunRaiseGiven_EmployeeMinimunRaiseGivenMustBeTrue()
	{
		// Arrange
		var internalEmployee = new InternalEmployee(
			"Broklyn", "Cannon", 5, 3000, false, 1);

		// Act
		await _employeeServiceFixture.EmployeeService
			.GiveRaiseAsync(internalEmployee, 100);

		// Assert
		Assert.True(internalEmployee.MinimumRaiseGiven);
	}

	[Fact]
	public async Task GiveRaise_MoreThanMinimunRaiseGiven_EmployeeMinimunRaiseGivenMustBeTrue()
	{
		// Arrange
		var internalEmployee = new InternalEmployee(
			"Broklyn", "Cannon", 5, 3000, false, 1);
		// Act
		await _employeeServiceFixture.EmployeeService
			.GiveRaiseAsync(internalEmployee, 200);
		// Assert
		Assert.False(internalEmployee.MinimumRaiseGiven);
	}	

	[Theory]
	[ClassData(typeof(StronglyTypedEmployeeServiceTestData_FromFile))]
	public async Task GiveRaise_RaiseGiven_EmployeeMinimunRaiseGivenMatchesValue(
		int raiseGiven, bool expectedValueForMinimunRaiseGiven)
	{
		// Arrange

		var internalEmployee = new InternalEmployee(
			"Brooklyn", "Cannon", 5, 3000, false, 1);

		// Act
		await _employeeServiceFixture.EmployeeService
			.GiveRaiseAsync(internalEmployee, raiseGiven);

		// Assert
		Assert.Equal(expectedValueForMinimunRaiseGiven, internalEmployee.MinimumRaiseGiven);
	}
}
