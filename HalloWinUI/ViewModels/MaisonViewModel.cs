using HalloWinUI.Data.Models;

namespace HalloWinUI.ViewModels
{
    public class MaisonViewModel : BaseViewModel
    {
        private readonly Maison _maison;

        public MaisonViewModel(Maison maison)
        {
            _maison = maison;

            // TODO: Validations
        }

        public int Id => _maison.Id;

        public string Adresse
        {
            get => _maison.Adresse;
            set
            {
                if (_maison.Adresse != value)
                {
                    _maison.Adresse = value;
                    RaisePropertyChanged();
                }
            }
        }

        public string CodePostal
        {
            get => _maison.CodePostal;
            set
            {
                if (_maison.CodePostal != value)
                {
                    _maison.CodePostal = value;
                    RaisePropertyChanged();
                }
            }
        }

        public string Ville
        {
            get => _maison.Ville;
            set
            {
                if (_maison.Ville != value)
                {
                    _maison.Ville = value;
                    RaisePropertyChanged();
                }
            }
        }

        public bool EstSignalee
        {
            get => _maison.EstSignalee;
            set
            {
                if (_maison.EstSignalee != value)
                {
                    _maison.EstSignalee = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(StatutTexte));
                    RaisePropertyChanged(nameof(StatutCouleur));
                }
            }
        }

        // Propriétés calculées

        public string StatutTexte => _maison.EstSignalee ? "Signalée" : "Sécuritaire";

        /// <summary>
        /// Couleurs foncées : contraste d'au moins 4,5:1 sur un fond clair
        /// </summary>
        public string StatutCouleur => _maison.EstSignalee ? "#C42B1C" : "#0F7B0F";

        // TODO: Quantité totale de bonbons de la maison (affichée sur la carte)
    }
}
