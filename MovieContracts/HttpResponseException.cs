namespace MovieApi.ServiceContracts
{
    public class HttpResponseException : Exception
    {
        public int StatusCode { get; }

        public string Detail { get; }

        public HttpResponseException(int statusCode, string detail)
        {
            StatusCode = statusCode;
            Detail = detail;
        }
    }
}
