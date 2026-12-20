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
    /// <summary>
    /// Page qui affiche les bonbons proposés par une maison
    /// </summary>
    public sealed partial class BonbonsMaisonPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        public BonbonsMaisonViewModel ViewModel { get; }

        public BonbonsMaisonPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new BonbonsMaisonViewModel(new BonbonDataprovider(_context));

            InitializeComponent();
        }

        // La maison sélectionnée est reçue en paramètre de navigation (depuis la carte de la maison)
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is MaisonViewModel maison)
            {
                ViewModel.ChargerBonbons(maison.Id, maison.Adresse);
            }
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void btnRetour_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }

        private void btnAjouterBonbon_Click(object sender, RoutedEventArgs e)
        {
            // On passe l'Id de la maison : le nouveau bonbon lui appartiendra
            Frame.Navigate(typeof(ModifierBonbonPage), ViewModel.MaisonId);
        }

        private void btnModifierBonbon_Click(object sender, RoutedEventArgs e)
        {
            // Le bouton est dans la carte : son DataContext est le bonbon de cette carte
            if (sender is Button bouton && bouton.DataContext is BonbonViewModel bonbon)
            {
                Frame.Navigate(typeof(ModifierBonbonPage), bonbon);
            }
        }

        private async void btnSuprimmerBonbon_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button bouton || bouton.DataContext is not BonbonViewModel bonbon)
            {
                return;
            }

            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer le bonbon",
                Content = $"Voulez-vous vraiment supprimer la maison « {bonbon.Nom} » ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await dialogue.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                ViewModel.SuprimmerBonbon(bonbon);
            }
        }
    }
}
