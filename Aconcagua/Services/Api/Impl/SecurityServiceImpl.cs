using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Api;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aconcagua.Services.Api.Impl {
    public class SecurityServiceImpl: SecurityService {


        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService api;

        public SecurityServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            this.api = new ApiServiceImpl(_httpClient, _authService);
        }

        public ApiRequest<SpringControlledPageRes<User>, Page<User>> Page(int page, int size) {
            return api
                .Get<SpringControlledPageRes<User>>($"/api/users")
                .Json().Debug()
                .Query(new { page, size })
                .Map(res => {
                    var page = new Page<User>();
                    foreach (var item in res.Content) {
                        page.Content.Add(item);
                    }
                    page.Pageable = res.Page;
                    Debug.WriteLine($"129B: {page.Pageable}");
                    return page;
                });
        }

        public ApiRequest<User, User> Find(string username) {
            return api
                .Get<User>($"/api/users/{username}")
                .Json().Debug();
        }

        public ApiRequest<string, string> Grant(string username, string role) {
            return api
                .Post<string>($"/api/users/{username}/permissions")
                .SetPayload(new { permission = role })
                .Debug()
                .ExpectNoContent();
        }

        public ApiRequest<string, string> Revoke(string username, string role) {
            return api
                .Delete<string>($"/api/users/{username}/permissions/{role}")
                .ExpectNoContent()
                .Debug();
        }

        public ApiRequest<string, string> DeleteUser(string username) {
            return api
                .Delete<string>($"/api/users/{username}")
                .ExpectNoContent()
                .Debug();
        }

        public ApiRequest<string, string> SignUp(string username, string password) {
            return api
                .Post<string>($"/api/signup")
                .SetPayload(new { username, password })
                .Debug()
                .ExpectNoContent();
        }


    }
}
