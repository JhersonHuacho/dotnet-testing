using EmployeeManagement.Business;
using EmployeeManagement.DataAccess.DbContexts;
using EmployeeManagement.DataAccess.Entities;
using EmployeeManagement.DataAccess.Services;
using EmployeeManagement.Test._05.IsolatingUnitTestsAndMocking.HttpMessageHandlers;
using EmployeeManagement.Test._05.IsolatingUnitTestsAndMocking.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit.Sdk;

namespace EmployeeManagement.Test._05.IsolatingUnitTestsAndMocking;

public class TestIsolationApproachesWithHttpClientTests
{
	[Fact]
	public async Task AttendCourseAsync_CourseAttended_SuggestedBonusMustCorrectlyBeRecalculated()
	{
		// => Arrange
		var connection = new SqliteConnection("DataSource=:memory:");
		connection.Open();

		var optionsBuilder = new DbContextOptionsBuilder<EmployeeDbContext>()
			.UseSqlite(connection);

		var dbContext = new EmployeeDbContext(optionsBuilder.Options);

		var employeeManagementDataRepository = new EmployeeManagementRepository(dbContext);

		var employeeService = new EmployeeService(
			employeeManagementDataRepository,
			new EmployeeFactory());

		// get course from database - "Dealing with Cutomers 101"
		var courseToAttend = await employeeManagementDataRepository
			.GetCourseAsync(Guid.Parse("37e03ca7-c730-4351-834c-b66f280cdb01"));

		// get existing employee - "Megan Jones"
		var internalEmployee = await employeeManagementDataRepository
			.GetInternalEmployeeAsync(Guid.Parse("f3b3b3b3-3b3b-3b3b-3b3b-3b3b3b3b3b3b"));

		if (courseToAttend == null || internalEmployee == null)
		{
			throw new XunitException("Arranging the test failed");
		}

		// expectec suggested bonus after attending the course
		var expectedSuggestedBonus = internalEmployee.YearsInService
			* (internalEmployee.AttendedCourses.Count + 1) * 100;

		// => Act
		await employeeService.AttendCourseAsync(internalEmployee, courseToAttend);

		// => Assert
		Assert.Equal(expectedSuggestedBonus, internalEmployee.SuggestedBonus);
	}

	[Fact]
	public async Task PromoteInternalEmployeeAsync_IsEligible_JobLevelMustBeIncreaset()
	{
		// => Arrange
		var httpClient = new HttpClient(new TestablePromotionEligibilityHandler(true));
		var internalEmployee = new InternalEmployee("Brooklyn", "Cannon", 5, 3000, false, 1);
		var promotionService = new PromotionService(
			httpClient, new EmployeeManagementTestDataRepository());

		// => Act
		await promotionService.PromoteInternalEmployeeAsync(internalEmployee);

		// => Assert
		Assert.Equal(2, internalEmployee.JobLevel);
	}
}
