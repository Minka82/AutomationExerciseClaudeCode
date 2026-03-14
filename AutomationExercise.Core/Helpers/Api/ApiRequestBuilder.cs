namespace AutomationExercise.Helpers.Api;

/// <summary>
/// Fluent builder for HttpRequestMessage.
/// Eliminates boilerplate from helper and test classes.
///
/// Usage:
///   var request = new ApiRequestBuilder()
///       .Post(ApiEndpoints.CreateAccount)
///       .WithFormField("email", email)
///       .WithFormField("password", password)
///       .Build();
///   var response = await Http.SendAsync(request);
///
/// Key design decisions:
///   - Builder instance is NOT reusable (call Build() once, then discard).
///   - Form data and query params are kept separate collections.
///   - GET requests ignore any accumulated form data (by design – GET has no body).
/// </summary>
public sealed class ApiRequestBuilder
{
    private HttpMethod                      _method      = HttpMethod.Get;
    private string                          _path        = string.Empty;
    private readonly Dictionary<string, string> _formData    = [];
    private readonly Dictionary<string, string> _queryParams = [];
    private readonly Dictionary<string, string> _headers     = [];

    // ──────────────────────────────────────────────────────────────────────────
    // HTTP method + path
    // ──────────────────────────────────────────────────────────────────────────

    public ApiRequestBuilder Get(string path)
    {
        _method = HttpMethod.Get;
        _path   = path;
        return this;
    }

    public ApiRequestBuilder Post(string path)
    {
        _method = HttpMethod.Post;
        _path   = path;
        return this;
    }

    public ApiRequestBuilder Delete(string path)
    {
        _method = HttpMethod.Delete;
        _path   = path;
        return this;
    }

    public ApiRequestBuilder Put(string path)
    {
        _method = HttpMethod.Put;
        _path   = path;
        return this;
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Request body / parameters
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>Adds a single field to the form-encoded body.</summary>
    public ApiRequestBuilder WithFormField(string name, string value)
    {
        _formData[name] = value;
        return this;
    }

    /// <summary>Adds multiple form fields from a dictionary (e.g. CreateUserRequest.ToFormData()).</summary>
    public ApiRequestBuilder WithFormData(IReadOnlyDictionary<string, string> data)
    {
        foreach (var kvp in data)
            _formData[kvp.Key] = kvp.Value;
        return this;
    }

    /// <summary>Appends a query string parameter. Safe to call multiple times.</summary>
    public ApiRequestBuilder WithQueryParam(string name, string value)
    {
        _queryParams[name] = value;
        return this;
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Headers
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>Adds or overrides a request header.</summary>
    public ApiRequestBuilder WithHeader(string name, string value)
    {
        _headers[name] = value;
        return this;
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Build
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Produces an HttpRequestMessage ready to pass to HttpClient.SendAsync().
    /// Do not reuse the builder after calling Build().
    /// </summary>
    public HttpRequestMessage Build()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_path,
            $"Call Get(), Post(), Delete(), or Put() before Build(). Path is empty.");

        var requestUri = BuildUri();
        var request    = new HttpRequestMessage(_method, requestUri);

        foreach (var (name, value) in _headers)
            request.Headers.TryAddWithoutValidation(name, value);

        // Only attach a body for non-GET requests that have form data
        if (_method != HttpMethod.Get && _formData.Count > 0)
            request.Content = new FormUrlEncodedContent(_formData);

        return request;
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    private string BuildUri()
    {
        if (_queryParams.Count == 0)
            return _path;

        var queryString = string.Join("&", _queryParams.Select(kvp =>
            $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

        return $"{_path}?{queryString}";
    }
}
