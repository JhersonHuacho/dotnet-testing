using EmployeeManagement.ActionFilters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeManagement.Test._07.UnitTestingMiddlewareFiltersAndServiceRegistrations
{
	public class CheckShowStatisticsHeaderTests
	{
		[Fact]
		public void OnActionExecuting_InvokeWithoutShowStatisticsHeader_ReturnsBadRequest()
		{
			// Arrange
			var httpContext = new DefaultHttpContext();
			var actionContext = new ActionContext(httpContext, new(), new(), new());
			var actionExecutingContext = new ActionExecutingContext(
				actionContext,
				new List<IFilterMetadata>(),
				new Dictionary<string, object>(),
				controller: null
			);

			var checkShowStatisticsHeader = new CheckShowStatisticsHeader();

			// Act
			checkShowStatisticsHeader.OnActionExecuting(actionExecutingContext);
			
			// Assert
			Assert.IsType<BadRequestResult>(actionExecutingContext.Result);
		}
	}
}
