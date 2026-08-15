using Aconcagua.Services;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Helpers {
    public class ItineraryLocalRepository {

        private readonly MapOverlayService mos;
        private readonly GMapControl mapControl;
        private readonly IItineraryService itineraryService;

        public ItineraryLocalRepository(MapOverlayService mos, GMapControl mapControl, IItineraryService itineraryService) {
            this.mos = mos;
            this.mapControl = mapControl;
            this.itineraryService = itineraryService;
        }

        


        


    }
}
