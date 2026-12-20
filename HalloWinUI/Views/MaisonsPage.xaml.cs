using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.ViewModels;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace HalloWinUI.Views
{
    public sealed partial class MaisonsPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        public MainMaisonsViewModel ViewModel { get; }

        public MaisonsPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new MainMaisonsViewModel(new MaisonDataProvider(_context));

            InitializeComponent();
        }

        // Appelée à chaque arrivée sur la page, y compris au retour de la page de modification
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ViewModel.ChargerMaisons();
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void btnAjouterMaison_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.AjouterMaison();
        }

        private void btnBonbon_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton && bouton.DataContext is MaisonViewModel maison)
            {
                Frame.Navigate(typeof(BonbonsMaisonPage), maison);
            }
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.MaisonSelectionnee is null)
            {
                return;
            }

            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer la demande",
                Content = $"Voulez-vous vraiment supprimer la maison « {ViewModel.MaisonSelectionnee.Adresse} » ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await dialogue.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                ViewModel.SupprimerMaison();
            }
        }

        private void chkSignaler_Click(object sender, RoutedEventArgs e)
        {
            // La case est dans la carte : son DataContext est la maison de cette carte
            if (sender is CheckBox caseACocher && caseACocher.DataContext is MaisonViewModel maison)
            {
                ViewModel.EnregistrerSignalement(maison);
            }
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton && bouton.DataContext is MaisonViewModel maison)
            {
                Frame.Navigate(typeof(ModifierMaisonPage), maison);
            }
        }
    }
}
