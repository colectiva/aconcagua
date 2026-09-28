using Aconcagua.Services.Classic;
using Aconcagua.Views.Branch.Windows;
using Aconcagua.Views.Itinerary;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;

namespace Aconcagua.Views.Shared.Map.Impl {
    public class BranchLocalManagerImpl : BranchLocalManager {

        private readonly BranchService branchService = Aconcagua.App.ServiceProvider.GetService<BranchService>()!;
        private readonly MarkerDesignRepository mdr = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;

        public BranchLocalManagerImpl() {
            mdr.OnBranchCreationRequested += Mdr_OnBranchCreationRequested;
        }

        private void Mdr_OnBranchCreationRequested(Views.Controls.DockMarker obj) {
            Debug.WriteLine("MDR EVENT !!!!!!!!!!!!!!!!!!!!!!!");
            var createWindow = new BranchCreationWindow(obj.DockData) {
                Owner = Application.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (createWindow.ShowDialog() == true) {
                var newFile = createWindow.Created;

                if (newFile == null) {
                    // s.Log("No se creó el itinerario. ");
                    return;
                }

            }
        }
    }
}
