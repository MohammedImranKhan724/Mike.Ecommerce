using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Shopping.Web.Services;

/// <summary>Decodes a JWT's payload into claims without validating the signature — validation
/// already happened server-side at Identity.API/the gateway; this is purely for building the
/// local cookie-auth ClaimsPrincipal from a token this app already trusts (it just received it
/// directly from Identity.API over the gateway).</summary>
public static class JwtClaimsParser
{
    public static IEnumerable<Claim> ParseClaims(string jwt)
    {
        var payload = jwt.Split('.')[1];
        var json = Encoding.UTF8.GetString(Base64UrlDecode(payload));

        using var document = JsonDocument.Parse(json);

        foreach (var property in document.RootElement.EnumerateObject())
        {
            if (property.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in property.Value.EnumerateArray())
                {
                    yield return new Claim(property.Name, item.GetString() ?? string.Empty);
                }
            }
            else
            {
                yield return new Claim(property.Name, property.Value.ToString());
            }
        }
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        padded += new string('=', (4 - padded.Length % 4) % 4);
        return Convert.FromBase64String(padded);
    }
}
