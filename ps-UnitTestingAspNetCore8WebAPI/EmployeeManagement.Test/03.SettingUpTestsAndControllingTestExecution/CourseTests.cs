using EmployeeManagement.DataAccess.Entities;

namespace EmployeeManagement.Test._03.SettingUpTestsAndControllingTestExecution;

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
