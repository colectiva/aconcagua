using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Branch.Controls {
    /// <summary>
    /// Interaction logic for BranchSelectorWindow.xaml
    /// </summary>
    public partial class BranchSelectorWindow : Window {

        private readonly BranchService _branchService =
            Aconcagua.App.ServiceProvider
                .GetService<BranchService>()!;

        private readonly TaskQueueService _tqs =
            Aconcagua.App.ServiceProvider
                .GetService<TaskQueueService>()!;

        private readonly Paginator<Models.Classic.Branch> paginator;

        private bool _initializingSelection;

        public Models.Classic.Branch? SelectedBranch { get; private set; }

        public BranchSelectorWindow(Models.Classic.Branch? initialBranch = null) {
            InitializeComponent();

            SelectedBranch = initialBranch;

            _branchService =
                Aconcagua.App.ServiceProvider
                    .GetService<BranchService>()!;

            paginator = new Paginator<Models.Classic.Branch>()
                .Loader(async (page, size) => {
                    var result = new Page<Models.Classic.Branch>();

                    await _tqs.RunTaskAsync(
                        $"Cargando ramales (Página {page})",
                        async (progress, token) => {
                            await _branchService
                                .Page(page, size)
                                .Debug()
                                .WithCancellation(token)
                                .ReportProgress(progress)
                                .Ok(p => {
                                    result = p;
                                })
                                .RunAsync();
                        });

                    return result;
                });

            MainPaginatorControl.Paginator = paginator;
            LstBranches.ItemsSource = paginator.Items;

            Loaded += BranchSelectorWindow_Loaded;
        }

        private async void BranchSelectorWindow_Loaded(
            object sender,
            RoutedEventArgs e) {
            await paginator.Load();

            if (SelectedBranch != null) {
                _initializingSelection = true;

                LstBranches.SelectedItem =
                    paginator.Items.FirstOrDefault(
                        x => x.Id == SelectedBranch.Id);

                _initializingSelection = false;
            }
        }

        private void LstBranches_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e) {
            if (_initializingSelection)
                return;
            if (LstBranches.SelectedItem is Models.Classic.Branch branch) {
                SelectedBranch = branch;

                DialogResult = true;
            }
        }
    }
}
