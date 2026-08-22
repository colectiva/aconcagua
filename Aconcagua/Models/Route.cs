using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;

namespace Aconcagua.Models {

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
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("availability")]
        public string Availability { get; set; }
        [JsonPropertyName("company_id")]
        public int CompanyId { get; set; }
        [JsonPropertyName("company")]
        public Company Company { get; set; }
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }

        public RouteDto() { }

    }

    public class Route {

        public int Id { get; set; }
        public string Description { get; set; }
        public Availability Availability { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Route() { }

        public Route(RouteDto data) {
            Id = data.Id;
            Description = data.Description;
            this.Availability = new Availability(data.Availability);
            CompanyId = data.CompanyId;
            Company = data.Company;
            CreatedAt = data.CreatedAt;
            UpdatedAt = data.UpdatedAt;
        }

    }


    public class RouteCreationRequest {
        [JsonPropertyName("itinerary_id")]
        public int ItineraryId { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("availability")]
        public string Availability { get; set; }
        [JsonPropertyName("company_id")]
        public int CompanyId { get; set; }
        [JsonPropertyName("start_time")]
        public TimeOnly StartTime { get; set; }

        public RouteCreationRequest() { }

        public RouteCreationRequest(
            int _itineraryId,
            string _description,
            Availability _availability,
            int _companyId,
            TimeOnly _startTime
        ): this() {
            ItineraryId = _itineraryId;
            Description = _description;
            Availability = _availability.ToString();
            CompanyId = _companyId;
            StartTime = _startTime;
        }

        public RouteCreationRequest(
            Models.Itinerary itinerary,
            string description,
            Availability availability,
            Company company,
            TimeOnly startTime
        ) : this(itinerary.Id, description, availability, company.Id, startTime) {

        }

    }

    public class RouteUpdateRequest {
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("availability")]
        public string Availability { get; set; }
        [JsonPropertyName("company_id")]
        public int CompanyId { get; set; }

        public RouteUpdateRequest() { }

        public RouteUpdateRequest(
            string _description,
            Availability _availability,
            int _companyId
        ) : this() {
            Description = _description;
            Availability = _availability.ToString();
            CompanyId = _companyId;
        }

        public RouteUpdateRequest(
            string description,
            Availability availability,
            Company company
        ) : this(description, availability, company.Id) {

        }

    }

}
