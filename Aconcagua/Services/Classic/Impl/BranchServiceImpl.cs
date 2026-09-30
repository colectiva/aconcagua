using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aconcagua.Services.Classic.Impl {
    public class BranchServiceImpl : BranchService {

        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService api;

        public BranchServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            this.api = new ApiServiceImpl(_httpClient, _authService);
        }
        public ApiRequest<SpringRes<EmbeddedBranch>, List<Branch>> FindByDay(char day) {
            return api
                .Get<SpringRes<EmbeddedBranch>>($"/api/branches/search/byDay")
                .Query(new { day, projection = "full" })
                .Map(x => {
                    var list = new List<Branch>();
                    foreach (var item in x.Embedded.Branches) {
                        list.Add(new Branch(item));
                    }
                    return list;
                }).Json().Debug();
        }

        public ApiRequest<List<DepartureDto>, List<Departure>> FindDepartures(char day, DateTime time) {
            var targetDate = time.ToString("yyyy-MM-dd");
            return api
                .Get<List<DepartureDto>>($"/branches/departures")
                .Query(new { day, targetDate })
                .Map(x => {
                    var list = new List<Departure>();
                    foreach (var item in x) {
                        list.Add(new Departure(item));
                    }
                    return list;
                }).Json().Debug();
        }


        public ApiRequest<SpringPageRes<EmbeddedBranch>, Page<Branch>> Page(int page, int size) {
            return api
                .Get<SpringPageRes<EmbeddedBranch>>("/api/branches")
                .Query(new { page, size, projection = "populated" })
                .Map(res => {
                    var page = new Page<Branch>();
                    foreach (var item in res.Embedded.Branches) {
                        if (item != null) page.Content.Add(new Branch(item));
                    }
                    page.Pageable = res.Page;
                    return page;
                })
                .Json().Debug();
        }
        public ApiRequest<BranchDto, Branch> Find(int id) {
            return api
                .Get<BranchDto>($"/api/branches/{id}")
                .Query(new { projection = "populated" })
                .Map(x => new Branch(x))
                .Json().Debug();
        }
        public ApiRequest<BranchDto, Branch> CreateFromDock(BranchRequestFromDockDto dto) {
            return api
                .Post<BranchDto>("/branches")
                .SetPayload(dto)
                .Map(x => new Branch(x))
                .Json().Debug();
        }
        public ApiRequest<BranchDto, Branch> Update(int id, BranchRequestFromDockDto dto) {
            return api
                .Put<BranchDto>($"/branches/{id}")
                .SetPayload(dto)
                .Map(x => new Branch(x))
                .Json().Debug();
        }
        public ApiRequest<BranchDto, Branch> Delete(int id) {
            return api
                .Delete<BranchDto>($"/api/branches/{id}")
                .Query(new { projection = "populated" })
                .Map(x => new Branch(x)).Debug();
        }
    }
}
