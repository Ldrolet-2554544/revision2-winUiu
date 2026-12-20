using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.ViewModels;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace HalloWinUI.Views
{
    /// <summary>
    /// Formulaire d'ajout et de modification d'un bonbon
    /// </summary>
    public sealed partial class ModifierBonbonPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        public ModifierBonbonViewModel ViewModel { get; }

        public ModifierBonbonPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new ModifierBonbonViewModel(new BonbonDataprovider(_context));

            InitializeComponent();
        }

        // Paramètre de navigation :
        //      - un BonbonViewModel → modification de ce bonbon (sur une copie)
        //      - un int (Id de la maison) → ajout d'un nouveau bonbon dans cette maison
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is BonbonViewModel bonbonAModifier)
            {
                ViewModel.PreparerModification(bonbonAModifier);
            }
            else if (e.Parameter is int maisonId)
            {
                ViewModel.PreparerAjout(maisonId);
            }
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }
        /// <summary>
        /// Enregistre la modification
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.Enregistrer())
            {
                Frame.GoBack();
            }
        }
        /// <summary>
        /// Annule la modification
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}
