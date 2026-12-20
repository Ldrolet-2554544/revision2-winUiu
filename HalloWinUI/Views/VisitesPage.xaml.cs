using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace HalloWinUI.Views
{
    public sealed partial class VisitesPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        public MainVisitesViewModel ViewModel { get; }

        public VisitesPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new MainVisitesViewModel(new EnfantDataProvider(_context), new VisiteDataProvider(_context));

            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            // Recharger les données à chaque navigation
            ViewModel.ChargerDonnees();
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }
    }
}
