using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Aconcagua.Models.Api.Security {

    public class Authority {
        [JsonProperty("authority")]
        public string Name { get; set; }
    }

    public class Role {
        public string Name { get; set; }
        public int Id { get; set; }
    }

    public class User {

        public bool AccountNonExpired { get; set; }
        public bool AccountNonLocked { get; set; }
        public List<Authority> Authorities { get; set; } = new List<Authority>();
        public bool CredentialsNonExpired { get; set; }
        public required string Email { get; set; }
        public bool Enabled { get; set; }
        public int Id { get; set; }
        public List<Role> Roles { get; set; } = new List<Role>();
        public required string Username { get; set; }

        public User() { }

    }
}
