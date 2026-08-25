using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Views.Test.Mock {
    public class MockStopover {
        public string Distance { get; set; }
        public MockStopover() { }
    }
    public class MockStopovers {

        public List<MockStopover> Stopovers { get; set; } = new() {
            new MockStopover() { Distance = "09:15:00" },
            new MockStopover() { Distance = "10:35:00" },
            new MockStopover() { Distance = "12:40:00" }
        };




    }
}
