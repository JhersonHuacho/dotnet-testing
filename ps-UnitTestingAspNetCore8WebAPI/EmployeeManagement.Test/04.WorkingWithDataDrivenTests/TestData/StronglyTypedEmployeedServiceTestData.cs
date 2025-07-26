namespace EmployeeManagement.Test._04.WorkingWithDataDrivenTests.TestData
{
	public class StronglyTypedEmployeedServiceTestData : TheoryData<int, bool>
	{
		public StronglyTypedEmployeedServiceTestData()
		{
			Add(100, true);
			Add(200, false);
		}
	}
}
