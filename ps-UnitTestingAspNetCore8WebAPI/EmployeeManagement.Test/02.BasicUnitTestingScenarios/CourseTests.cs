using EmployeeManagement.DataAccess.Entities;

namespace EmployeeManagement.Test._02.BasicUnitTestingScenarios;

public class CourseTests
{
	public void CourseConstructor_ConstructCourse_IsNewMustBeTrue()
	{
		// Arrange
		// Act
		var course = new Course("Disaster Management 101");
		// Assert
		Assert.True(course.IsNew);
	}
}
