using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HalloWinUI.ViewModels
{
    public class BonbonViewModel : ValidableViewModel
    {
        private readonly Bonbon _bonbon;

        public BonbonViewModel(Bonbon bonbon)
        {
            _bonbon = bonbon;

            _errors.Add(nameof(Nom), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Quantite), new ObservableCollection<ValidationResult>());
        }

        public int Id => _bonbon.Id;

        public int MaisonId => _bonbon.MaisonId;

        /// <summary>
        /// Crée une copie du bonbon : le formulaire de modification travaille sur cette copie,
        /// donc Annuler ne modifie pas le bonbon affiché dans la liste.
        /// </summary>
        public Bonbon CreerCopie()
        {
            return new Bonbon
            {
                Id = _bonbon.Id,
                Nom = _bonbon.Nom,
                Quantite = _bonbon.Quantite,
                Categorie = _bonbon.Categorie,
                MaisonId = _bonbon.MaisonId
            };
        }

        [MinLength(3, ErrorMessage = "Le nom doit contenir au moins 3 caractères.")]
        [MaxLength(50, ErrorMessage = "Le nom doit contenir au maximum 50 caractères.")]
        [RegularExpression(@"^[^{}<>\[\]#*@]*$",
            ErrorMessage = "Le nom ne doit pas contenir les caractères suivants : {{}}<>[]#*@")]
        public string Nom
        {
            get => _bonbon.Nom;
            set
            {
                if (_bonbon.Nom != value)
                {
                    _bonbon.Nom = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }
        [Range(1, 500, ErrorMessage = "Le nombre de bonbons doit être entre 1 et 500 unités")]
        public int Quantite
        {
            get => _bonbon.Quantite;
            set
            {
                if (_bonbon.Quantite != value)
                {
                    _bonbon.Quantite = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        public CategorieBonbon Categorie
        {
            get => _bonbon.Categorie;
            set
            {
                if (_bonbon.Categorie != value)
                {
                    _bonbon.Categorie = value;
                    RaisePropertyChanged();
                }
            }
        }

        public bool validerTout()
        {
            Validate(Nom, nameof(Nom));
            Validate(Quantite, nameof(Quantite));
            return EstValide;
        }
    }
}
