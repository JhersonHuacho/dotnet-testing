using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace CarvedRock.InnerLoop.IntegrationTests.Utilities
{
	public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
	{
		private readonly AuthenticationSchemeOptions _options;
		private readonly ILoggerFactory _loggerFactory;
		private readonly UrlEncoder _urlEncoder;

		public const string SchemeName = "TestScheme";

		public TestAuthHandler(
			IOptionsMonitor<AuthenticationSchemeOptions> options,
			ILoggerFactory loggerFactory,
			UrlEncoder urlEncoder) : base(options, loggerFactory, urlEncoder)
		{
			_options = options.CurrentValue;
			_loggerFactory = loggerFactory;
			_urlEncoder = urlEncoder;
		}

		protected override Task<AuthenticateResult> HandleAuthenticateAsync()
		{
			if (!Context.Request.Headers.TryGetValue("X-Authorization", out var value))
			{
				return Task.FromResult(AuthenticateResult.Fail("No X-Authorization Header"));
			}

			var userName = value.First();

			var claims = new List<Claim>
			{
				new Claim("name", userName!),				
			};
			claims.AddRange(GetClaimsFromHttpHeaders());

			var identity = new ClaimsIdentity(claims, "TestAuthType");

			var principal = new ClaimsPrincipal(identity);
			var ticket = new AuthenticationTicket(principal, SchemeName);

			var result = AuthenticateResult.Success(ticket);

			return Task.FromResult(result);
		}

		private IEnumerable<Claim> GetClaimsFromHttpHeaders()
		{
			var headers = Context.Request.Headers;

			return (from header in headers
					where header.Key.StartsWith("X-Test-")
					let claimType = header.Key.Replace("X-Test-", "")
					select new Claim(claimType, header.Value!));
		}
	}
}
