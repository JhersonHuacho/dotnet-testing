using EmployeeManagement.Business;
using EmployeeManagement.DataAccess.Entities;
using EmployeeManagement.DataAccess.Services;
using EmployeeManagement.Test._05.IsolatingUnitTestsAndMocking.Services;
using Moq;

namespace EmployeeManagement.Test._05.IsolatingUnitTestsAndMocking;

public class MoqTests
{
	[Fact]
	public void FetchInternalEmployee_EmployeeFetched_SuggestedBonusMustBeCalculated_WithoutMoq()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();

		var employeeFactory = new EmployeeFactory();

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			employeeFactory);

		// Act
		var employee = employeeService
			.FetchInternalEmployee(Guid.Parse("72f2f5fe-e50c-4966-8420-d50258aefdcb"));

		// Assert		
		Assert.Equal(400, employee.SuggestedBonus);
	}

	[Fact]
	public void FetchInternalEmployee_EmployeeFetched_SuggestedBonusMustBeCalculated_WithMoq()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();

		//var employeeFactory = new EmployeeFactory();
		var employeeFactory = new Mock<EmployeeFactory>();

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			employeeFactory.Object);

		// Act
		var employee = employeeService
			.FetchInternalEmployee(Guid.Parse("72f2f5fe-e50c-4966-8420-d50258aefdcb"));

		// Assert		
		Assert.Equal(400, employee.SuggestedBonus);
	}

	[Fact]
	public void CreateInternalEmployee_InternalEmployeeCreated_SuggestedBonusMustBeCalculated_WithMoq()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();
		
		var employeeFactoryMock = new Mock<EmployeeFactory>();
		employeeFactoryMock.Setup(ef => ef
			.CreateEmployee(It.IsAny<string>(), It.IsAny<string>(), null, false))
			.Returns(new InternalEmployee("Kevin", "Dockx", 5, 2500, false, 1));

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			employeeFactoryMock.Object);

		decimal suggestedBonus = 1000;

		// Act
		var employee = employeeService
			.CreateInternalEmployee("Kevin", "Dockx");

		// Assert		
		Assert.Equal(suggestedBonus, employee.SuggestedBonus);
	}

	[Fact]
	public void CreateInternalEmployee_InternalEmployeeCreated_SuggestedBonusMustBeCalculated_WithMoq_V2()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();

		var employeeFactoryMock = new Mock<EmployeeFactory>();
		employeeFactoryMock.Setup(ef => ef
			.CreateEmployee("Kevin", It.IsAny<string>(), null, false))
			.Returns(new InternalEmployee("Kevin", "Dockx", 5, 2500, false, 1));
		employeeFactoryMock.Setup(ef => ef
			.CreateEmployee("Sandy", It.IsAny<string>(), null, false))
			.Returns(new InternalEmployee("Sandy", "Dockx", 5, 3000, false, 1));

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			employeeFactoryMock.Object);

		decimal suggestedBonus = 1000;

		// Act
		var employee = employeeService
			.CreateInternalEmployee("Sandy", "Dockx");

		// Assert		
		Assert.Equal(suggestedBonus, employee.SuggestedBonus);
	}

	[Fact]
	public void CreateInternalEmployee_InternalEmployeeCreated_SuggestedBonusMustBeCalculated_WithMoq_V3()
	{
		// Arrange
		var employeeManagementTestDataRepository =
			new EmployeeManagementTestDataRepository();

		var employeeFactoryMock = new Mock<EmployeeFactory>();
		//employeeFactoryMock.Setup(ef => ef
		//	.CreateEmployee("Kevin", It.IsAny<string>(), null, false))
		//	.Returns(new InternalEmployee("Kevin", "Dockx", 5, 2500, false, 1));
		//employeeFactoryMock.Setup(ef => ef
		//	.CreateEmployee("Sandy", It.IsAny<string>(), null, false))
		//	.Returns(new InternalEmployee("Sandy", "Dockx", 5, 3000, false, 1));
		employeeFactoryMock.Setup(ef => ef
			.CreateEmployee(
				It.Is<string>(value => value.Contains("a")), 
				It.IsAny<string>(), 
				null, 
				false))
			.Returns(new InternalEmployee("SomeoneWithAna", "Dockx", 5, 3000, false, 1));

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepository,
			employeeFactoryMock.Object);

		decimal suggestedBonus = 1000;

		// Act
		var employee = employeeService
			.CreateInternalEmployee("Sandy", "Dockx");

		// Assert		
		Assert.Equal(suggestedBonus, employee.SuggestedBonus);
	}

	[Fact]
	public void FetchInternalEmployee_EmployeeFetched_SuggestedBonusMustBeCalculated_WithMoqInterface()
	{
		// Arrange		
		var employeeManagementTestDataRepositoryMock =
			new Mock<IEmployeeManagementRepository>();

		employeeManagementTestDataRepositoryMock
			.Setup(m => m.GetInternalEmployee(It.IsAny<Guid>()))
			.Returns(new InternalEmployee("Tony", "Hall", 2, 2500, false, 2) 
			{
				AttendedCourses = new List<Course>
				{
					new Course("C# for Beginners"),
					new Course("Advanced C#")
				},
			});

		var employeeFactory = new Mock<EmployeeFactory>();

		var employeeService = new EmployeeService(
			employeeManagementTestDataRepositoryMock.Object,
			employeeFactory.Object);

		// Act
		var employee = employeeService
			.FetchInternalEmployee(Guid.Empty);

		// Assert		
		Assert.Equal(400, employee.SuggestedBonus);
	}

	[Fact]
	public async Task FetchInternalEmployee_EmployeeFetched_SuggestedBonusMustBeCalculated_MoqInterface_Async()
	{
		// => Arrange		
		var employeeManagementTestDataRepositoryMock = 
			new Mock<IEmployeeManagementRepository>();

		employeeManagementTestDataRepositoryMock
			.Setup(m => m.GetInternalEmployeeAsync(It.IsAny<Guid>()))
			.ReturnsAsync(new InternalEmployee("Tony", "Hall", 2, 2500, false, 2)
			{
				AttendedCourses = new List<Course>
				{
					new Course("A course"),
					new Course("Another course")
				}
			});

		var employeeFactoryMock = new Mock<EmployeeFactory>();
		var employeeService = new EmployeeService(
			employeeManagementTestDataRepositoryMock.Object,
			employeeFactoryMock.Object);

		// => Act
		//var employee = employeeService.FetchInternalEmployee(Guid.Parse("72f2f5fe-e50c-4966-8420-d50258aefdcb"));
		var employee = await employeeService.FetchInternalEmployeeAsync(Guid.Empty);

		// => Assert
		Assert.Equal(400, employee.SuggestedBonus);
	}
}
