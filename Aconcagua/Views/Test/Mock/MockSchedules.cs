using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Views.Test.Mock {
    public class MockSchedule {
        public TimeOnly Time { get; set; }
        public MockSchedule() { }
    }
    public class MockSchedules {

        public List<MockSchedule> Schedules { get; set; } = new() {
            new MockSchedule() { Time = TimeOnly.Parse("09:36") },
            new MockSchedule() { Time = TimeOnly.Parse("12:58") },
            new MockSchedule() { Time = TimeOnly.Parse("19:15") }
        };




    }
}
