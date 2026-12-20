using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace HalloWinUI.ViewModels.Pages
{
    /// <summary>
    /// ViewModel de la page des bonbons d'une maison
    /// </summary>
    public class BonbonsMaisonViewModel : BaseViewModel
    {
        private readonly IBonbonDataprovider _bonbonDataProvider;

        /// <summary>
        /// Les bonbons de la maison affichée
        /// </summary>
        public ObservableCollection<BonbonViewModel> Bonbons { get; } = new ObservableCollection<BonbonViewModel>();

        /// <summary>
        /// Id de la maison dont on affiche les bonbons (servira pour l'ajout d'un bonbon)
        /// </summary>
        public int MaisonId { get; private set; }

        private string _adresseMaison = string.Empty;

        /// <summary>
        /// Adresse de la maison, affichée dans le titre de la page
        /// </summary>
        public string AdresseMaison
        {
            get => _adresseMaison;
            set
            {
                if (_adresseMaison != value)
                {
                    _adresseMaison = value;
                    RaisePropertyChanged();
                }
            }
        }

        private BonbonViewModel? _bonbonSelectionne;

        /// <summary>
        /// Le bonbon sélectionné dans la liste (servira pour la modification et la suppression)
        /// </summary>
        public BonbonViewModel? BonbonSelectionne
        {
            get => _bonbonSelectionne;
            set
            {
                if (_bonbonSelectionne != value)
                {
                    _bonbonSelectionne = value;
                    RaisePropertyChanged();
                }
            }
        }

        public BonbonsMaisonViewModel(IBonbonDataprovider bonbonDataProvider)
        {
            _bonbonDataProvider = bonbonDataProvider;
        }

        /// <summary>
        /// Charge dans la liste les bonbons de la maison passée en paramètre
        /// </summary>
        /// <param name="maisonId">Id de la maison dont on veut les bonbons</param>
        /// <param name="adresseMaison">Adresse de la maison, affichée dans le titre</param>
        public void ChargerBonbons(int maisonId, string adresseMaison)
        {
            MaisonId = maisonId;
            AdresseMaison = adresseMaison;

            Bonbons.Clear();
            List<Bonbon> bonbons = _bonbonDataProvider.GetBonbonsParMaison(maisonId);

            foreach (Bonbon bonbon in bonbons)
            {
                Bonbons.Add(new BonbonViewModel(bonbon));
            }
        }

        public void SuprimmerBonbon(BonbonViewModel bonbon)
        {
            if (bonbon == null)
            {
                return;
            }

            _bonbonDataProvider.SupprimerBonbon(bonbon.Id);
            ChargerBonbons(MaisonId, AdresseMaison);
        }
    }
}
