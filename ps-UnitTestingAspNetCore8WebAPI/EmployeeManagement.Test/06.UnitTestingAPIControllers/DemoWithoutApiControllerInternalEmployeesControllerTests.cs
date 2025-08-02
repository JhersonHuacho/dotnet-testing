using AutoMapper;
using EmployeeManagement.Business;
using EmployeeManagement.Controllers;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace EmployeeManagement.Test._06.UnitTestingAPIControllers
{
	public class DemoWithoutApiControllerInternalEmployeesControllerTests
	{
		[Fact]
		public async Task CreateInternalEmployee_InvalidInput_MustReturnBadRequest()
		{
			// Arrange
			var employeeServiceMock = new Mock<IEmployeeService>();
			var mapperMock = new Mock<IMapper>();
			var controller = new DemoWithoutApiControllerInternalEmployeesController(
				employeeServiceMock.Object, mapperMock.Object);

			var internalEmployeeForCreationDto = new InternalEmployeeForCreationDto();			

			controller.ModelState.AddModelError("FirstName", "Required");
			// Act
			var result = await controller.CreateInternalEmployee(internalEmployeeForCreationDto);

			// Assert
			var actionResult = Assert.IsType<ActionResult<InternalEmployeeDto>>(result);
			var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
			
			Assert.IsType<SerializableError>(badRequestResult.Value);
			//Assert.NotNull(badRequestResult.Value);
		}

		// Demo - Testing with HttpContext.User
		[Fact]
		public void GetProtectedInternalEmployees_GetActionForUserInAdminRole_MustRedirectToGetInternalEmployeesOnProtectedInternalEmployees()
		{
			// Arrange
			var employeeServiceMock = new Mock<IEmployeeService>();
			var mapperMock = new Mock<IMapper>();
			var demoController = new DemoWithoutApiControllerInternalEmployeesController(
				employeeServiceMock.Object, mapperMock.Object);

			var useClaims = new List<Claim>()
			{
				new Claim(ClaimTypes.Name, "Karen"),
				new Claim(ClaimTypes.Role, "Admin")
			};

			var claimsIdentity = new ClaimsIdentity(useClaims, "UnitTest");
			var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

			var httpContext = new DefaultHttpContext() 
			{
				User = claimsPrincipal
			};

			demoController.ControllerContext = new ControllerContext()
			{
				HttpContext = httpContext
			};

			// Act
			var result = demoController.GetProtectedInternalEmployees();

			// Assert
			var actionResult = Assert.IsAssignableFrom<IActionResult>(result);
			var redirectToActionResult = Assert.IsType<RedirectToActionResult>(actionResult);

			Assert.Equal("GetInternalEmployees", redirectToActionResult.ActionName);
			Assert.Equal("ProtectedInternalEmployees", redirectToActionResult.ControllerName);
		}

		[Fact]
		public void GetProtectedInternalEmployees_GetActionForUserInAdminRole_MustRedirectToGetInternalEmployeesOnProtectedInternalEmployees_WithMock()
		{
			// Arrange
			var employeeServiceMock = new Mock<IEmployeeService>();
			var mapperMock = new Mock<IMapper>();
			var demoController = new DemoWithoutApiControllerInternalEmployeesController(
				employeeServiceMock.Object, mapperMock.Object);

			var mockPrincipal = new Mock<ClaimsPrincipal>();
			mockPrincipal.Setup(p => p.IsInRole(It.Is<string>(s => s == "Admin")))
				.Returns(true);

			var httpContextMock = new Mock<HttpContext>();
			httpContextMock.Setup(c => c.User)
				.Returns(mockPrincipal.Object);

			demoController.ControllerContext = new ControllerContext()
			{
				HttpContext = httpContextMock.Object
			};

			// Act
			var result = demoController.GetProtectedInternalEmployees();

			// Assert
			var actionResult = Assert.IsAssignableFrom<IActionResult>(result);
			var redirectToActionResult = Assert.IsType<RedirectToActionResult>(actionResult);

			Assert.Equal("GetInternalEmployees", redirectToActionResult.ActionName);
			Assert.Equal("ProtectedInternalEmployees", redirectToActionResult.ControllerName);
		}
	}
}
