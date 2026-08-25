using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Api {
    public interface SecurityService {

        ApiRequest<SpringControlledPageRes<User>, Page<User>> Page(int page, int size);
        ApiRequest<User, User> Find(string username);
        ApiRequest<List<Role>, List<Role>> GetRolesFor(string username);
        ApiRequest<string, string> Grant(string username, string role);

        ApiRequest<string, string> Revoke(string username, string role);
        ApiRequest<string, string> DeleteUser(string username);

    }
}
