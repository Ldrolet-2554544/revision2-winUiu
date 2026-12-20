using HalloWinUI.Data.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace HalloWinUI.ViewModels
{
    public class MaisonViewModel : ValidableViewModel
    {
        private readonly Maison _maison;
        /// <summary>
        /// Nombre de bonbons associés à la maison
        /// </summary>
        public int NombreBonbon { get; set; }

        public MaisonViewModel(Maison maison)
        {
            _maison = maison;
            _errors.Add(nameof(Adresse), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(CodePostal), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Ville), new ObservableCollection<ValidationResult>());
        }

        public int Id => _maison.Id;

        [MaxLength(100, ErrorMessage = "L'adresse doit contenir au maximum 100 caractères")]
        [MinLength(5, ErrorMessage = "L'adresse doit contenir au moins 2 caractères")]
        public string Adresse
        {
            get => _maison.Adresse;
            set
            {
                if (_maison.Adresse != value)
                {
                    _maison.Adresse = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        [RegularExpression(@"^[GHJ][0-9][ABCEGHJKLMNPRSTVWXYZ]\s?[0-9][ABCEGHJKLMNPRSTVWXYZ][0-9]$",
    ErrorMessage = "Le code postal doit être au format Candadien Québécois.")]
        public string CodePostal
        {
            get => _maison.CodePostal;
            set
            {
                if (_maison.CodePostal != value)
                {
                    _maison.CodePostal = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        [MaxLength(50, ErrorMessage = "La ville doit contenir au maximum 50 caractères")]
        [MinLength(2, ErrorMessage = "La ville doit contenir au moins 2 caractères")]
        public string Ville
        {
            get => _maison.Ville;
            set
            {
                if (_maison.Ville != value)
                {
                    _maison.Ville = value;
                    Validate(value);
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

        public bool validerTout()
        {
            Validate(Adresse, nameof(Adresse));
            Validate(CodePostal, nameof(CodePostal));
            Validate(Ville, nameof(Ville));
            return EstValide;
        }
    }
}
