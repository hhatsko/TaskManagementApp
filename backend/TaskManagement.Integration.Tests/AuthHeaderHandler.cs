using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace TaskManagement.Integration.Tests
{
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly string _token;

        public AuthHeaderHandler(string token)
        {
            _token = token;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(_token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            }
            return base.SendAsync(request, cancellationToken);
        }
    }
}
