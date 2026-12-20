using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.ViewModels;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace HalloWinUI.Views
{
    public sealed partial class ModifierMaisonPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        public ModifierMaisonViewModel ViewModel { get; }

        public ModifierMaisonPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new ModifierMaisonViewModel(new MaisonDataProvider(_context));

            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is MaisonViewModel maisonAModifier)
            {
                // On travaille sur une copie : si l'utilisateur annule,
                // la maison affichée dans la liste n'est pas modifiée.
                Maison copie = new Maison
                {
                    Id = maisonAModifier.Id,
                    Adresse = maisonAModifier.Adresse,
                    CodePostal = maisonAModifier.CodePostal,
                    Ville = maisonAModifier.Ville,
                    EstSignalee = maisonAModifier.EstSignalee
                };

                ViewModel.MaisonEdit = new MaisonViewModel(copie);
            }
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            // Les erreurs de validation sont affichées sous les champs : on reste sur la page si le formulaire est invalide
            if (ViewModel.Enregistrer())
            {
                Frame.GoBack();
            }
        }
        ///
        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}
