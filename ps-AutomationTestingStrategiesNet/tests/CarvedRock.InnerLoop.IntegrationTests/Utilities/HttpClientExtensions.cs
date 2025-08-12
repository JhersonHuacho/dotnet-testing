using System.Net;
using System.Text.Json;
using Xunit.Abstractions;

namespace CarvedRock.InnerLoop.IntegrationTests.Utilities
{
	public static class HttpClientExtensions
	{
		private static readonly JsonSerializerOptions _jsonPrintOptions = new()
		{
			WriteIndented = true,
		};

		private static readonly JsonSerializerOptions _jsonDeserializeOptions = new()
		{
			PropertyNameCaseInsensitive = true,
		};

		public static async Task<T?> GetJsonResultAsync<T>(this HttpClient httpClient, 
			string url, HttpStatusCode expectedStatus, ITestOutputHelper output)
		{
			var response = await httpClient.GetAsync(url);
			return await DeserializeAndCheckResponse<T>(response, expectedStatus, output);
		}

		public static async Task<T?> PostForJsonResultAsync<T>(this HttpClient httpClient,
			string url, object content, HttpStatusCode expectedStatus, ITestOutputHelper output)
		{
			var response = await httpClient.PostAsJsonAsync(url, content);
			return await DeserializeAndCheckResponse<T>(response, expectedStatus, output);
		}

		private static async Task<T> DeserializeAndCheckResponse<T>(HttpResponseMessage response,
			HttpStatusCode expectedStatus, ITestOutputHelper output)
		{			
			var stringContent = await response.Content.ReadAsStringAsync();
			try
			{
				Assert.Equal(expectedStatus, response.StatusCode);
				var result = JsonSerializer.Deserialize<T>(stringContent, _jsonDeserializeOptions);				
				Assert.NotNull(result);
				return result;
			}
			catch (Exception)
			{
				WriteOutput(stringContent, output);
				throw;
			}
		}
		private static void WriteOutput(string stringContent, ITestOutputHelper output)
		{
			string? outputText;
			try
			{
				var jsonContent = JsonDocument.Parse(stringContent);
				outputText = JsonSerializer.Serialize(jsonContent, _jsonPrintOptions);
			}
			catch
			{
				outputText = stringContent;
			}
			output.WriteLine(outputText);
		}
	}
}
