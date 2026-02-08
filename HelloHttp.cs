using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using MyHttpFunc.Services;

namespace Company.Function;

public class HelloHttp
{
    private readonly ILogger<HelloHttp> _logger;
    private readonly IHelloServicePaul _paul;

    public HelloHttp(ILogger<HelloHttp> logger, IHelloServicePaul paul)
    {
        _logger = logger;
        _paul = paul;
    }

    [Function("HelloHttp")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        // Lire ?name=...&age=...
        var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
        var name = query.Get("name");
        var ageValue = query.Get("age");

        // Validation -> erreurs format 2
        var details = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
            details.Add("name is required");

        if (!int.TryParse(ageValue, out var age))
            details.Add("age must be an integer");
        else if (age <= 0)
            details.Add("age must be > 0");

        if (details.Count > 0)
        {
            var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
            await badResponse.WriteAsJsonAsync(new
            {
                error = "validation_failed",
                details
            });
            return badResponse;
        }

        // Paul fabrique la réponse (model JSON figé: name + age)
        var payload = _paul.BuildResponse(name!, age);

        // Retour JSON
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(payload);
        return response;
    }
}
