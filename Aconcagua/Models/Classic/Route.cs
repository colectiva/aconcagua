using Aconcagua.Models.Api;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;

namespace Aconcagua.Models.Classic {

    public class Availability : INotifyPropertyChanged {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void NotifyAll() {
            OnPropertyChanged(nameof(Raw));
            OnPropertyChanged(nameof(Monday));
            OnPropertyChanged(nameof(Tuesday));
            OnPropertyChanged(nameof(Wednesday));
            OnPropertyChanged(nameof(Thursday));
            OnPropertyChanged(nameof(Friday));
            OnPropertyChanged(nameof(Saturday));
            OnPropertyChanged(nameof(Sunday));
            OnPropertyChanged(nameof(Holiday));
            OnPropertyChanged(nameof(WorkingDays));
            OnPropertyChanged(nameof(Weekend));
            OnPropertyChanged(nameof(WeekendsAndHolidays));
        }

        private string _raw = "";
        public string Raw {
            get => _raw;
            set {
                if (_raw != value) {
                    _raw = value ?? "";
                    NotifyAll();
                }
            }
        }

        private void add(char c) {
            Raw ??= "";
            Raw = Raw.Contains(c) ? Raw : Raw + c;
        }

        private void remove(char c) {
            Raw ??= "";
            Raw = Raw.Replace(c.ToString(), "");
        }

        private static char D = 'D';
        private static char L = 'L';
        private static char M = 'M';
        private static char X = 'X';
        private static char J = 'J';
        private static char V = 'V';
        private static char S = 'S';
        private static char F = 'F';

        public bool Sunday { get { return Raw.Contains(D); } set { if (value) add(D); else remove(D); } }
        public bool Monday { get { return Raw.Contains(L); } set { if (value) add(L); else remove(L); } }
        public bool Tuesday { get { return Raw.Contains(M); } set { if (value) add(M); else remove(M); } }
        public bool Wednesday { get { return Raw.Contains(X); } set { if (value) add(X); else remove(X); } }
        public bool Thursday { get { return Raw.Contains(J); } set { if (value) add(J); else remove(J); } }
        public bool Friday { get { return Raw.Contains(V); } set { if (value) add(V); else remove(V); } }
        public bool Saturday { get { return Raw.Contains(S); } set { if (value) add(S); else remove(S); } }
        public bool Holiday { get { return Raw.Contains(F); } set { if (value) add(F); else remove(F); } }

        public bool WorkingDays { 
            get { return Monday && Tuesday && Wednesday && Thursday && Friday; }
            set { Monday = value; Tuesday = value; Wednesday = value; Thursday = value; Friday = value; }
        }

        public bool Weekend {
            get { return Saturday && Sunday; }
            set {  Saturday = value;  Sunday = value; }
        }

        public bool WeekendsAndHolidays {
            get { return Weekend && Holiday; }
            set { Weekend = value; Holiday = value; }
        }

        public Availability() {

        }

        public Availability(string raw) {
            Raw = raw;
        }

        public override string ToString() {
            return Raw;
        }


    }
    public class RouteDto {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonIgnore]
        public string Availability { get; set; }
        [JsonPropertyName("itinerary")]
        public ItineraryDto Itinerary { get; set; }
        [JsonPropertyName("branch")]
        public BranchDto Branch { get; set; }
        [JsonIgnore]
        public Company Company { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; }
        [JsonPropertyName("conditions")]
        public List<RouteConditionDto> Conditions { get; set; }
        [JsonPropertyName("original")]
        public Boolean Original { get; set; }

        public RouteDto() { }

    }

    public class Route {
        [JsonIgnore]
        public Uri Self => new Uri($"/api/routes/{Id}", UriKind.Relative);
        public Uri GetAbsoluteUri(Uri baseUri) {
            return new Uri(baseUri, Self);
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Branch Branch { get; set; }
        [Obsolete]
        [JsonIgnore]
        public Availability Availability { get; set; }
        [Obsolete]
        [JsonIgnore]
        public Company Company { get; set; }
        public Itinerary Itinerary { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<RouteCondition> Conditions { get; set; }
        [JsonPropertyName("original")]
        public Boolean Original { get; set; }

        public Route() { }

        public Route(RouteDto data) {
            Id = data.Id;
            Description = data.Description;
            //this.Availability = new Availability(data.Availability);
            // Company = data.Company;
            if(data.Branch != null) Branch = new Branch(data.Branch);
            if(data.Itinerary != null) Itinerary = new Itinerary(data.Itinerary);
            CreatedAt = data.CreatedAt;
            UpdatedAt = data.UpdatedAt;
            if(data.Conditions != null) {
                this.Conditions = new List<RouteCondition>();
                foreach(var item in data.Conditions) {
                    this.Conditions.Add(new RouteCondition(item));
                }
            }
            if(data.Original != null) {
                this.Original = data.Original;
            }
            Name = data.Name;
        }

        public static Route Mapper(RouteDto data) {
            return new Route(data);
        }

    }

    public class EmbeddedRoute: IEmbedded<RouteDto> {
        [JsonPropertyName("routes")]
        public List<RouteDto> Items { get; set; } 
    }

    public class RouteCreationRequestRaw {
        public int itineraryId { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int branchId { get; set; }
        public TimeOnly startTime { get; set; }
        public bool original { get; set; }

        /* new {
            itineraryId = request.ItineraryId,
                    description = request.Description,
                    name = request.Name,
                    startTime = request.StartTime,
                    branchId = request.BranchId,
                    original = request.Original
        } //*/
    }

    public class RouteCreationRequest {
        [JsonPropertyName("itinerary")]
        public int ItineraryId { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("branchId")]
        public int BranchId { get; set; }
        [JsonPropertyName("start_time")]
        public TimeOnly StartTime { get; set; }
        [JsonPropertyName("original")]
        public bool Original { get; set; }

        public RouteCreationRequest() { }

        public RouteCreationRequest(
            int _itineraryURI,
            string _description,
            TimeOnly _startTime,
            string _name,
            int _branchId
        ): this() {
            ItineraryId = _itineraryURI;
            Description = _description;
            StartTime = _startTime;
            Name = _name;
            BranchId = _branchId;
        }

        [JsonIgnore]
        public RouteCreationRequestRaw Payload {
            get {
                return new RouteCreationRequestRaw() {
                    itineraryId = this.ItineraryId,
                    description = this.Description,
                    name = this.Name,
                    startTime = this.StartTime,
                    branchId = this.BranchId,
                    original = this.Original
                };
            }
        }


    }

    public class RouteUpdateRequest {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("itinerary")]
        public int ItineraryId { get; set; }
        [JsonPropertyName("branchId")]
        public int BranchId { get; set; }
        [JsonPropertyName("original")]
        public bool Original { get; set; }

        public RouteUpdateRequest() { }

        public RouteUpdateRequest(
            string _name,
            string _description,
            int itineraryId,
            int branchId
        ) : this() {
            Name = _name;
            Description = _description;
            ItineraryId = itineraryId;
            BranchId = branchId;
        }


    }

}
