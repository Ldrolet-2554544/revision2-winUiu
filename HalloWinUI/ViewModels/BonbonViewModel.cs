using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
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
        }

        public int Id => _bonbon.Id;

        [MinLength(3, ErrorMessage = "Le nom doit contenir au moins 3 caractères.")]
        [MaxLength(50, ErrorMessage = "Le nom doit contenir au maximum 50 caractères.")]
        [RegularExpression(@"^[^{}<>\[\]#*@]*$",
            ErrorMessage = "Le nom ne doit pas contenir les caractères suivants : {}<>[]#*@")]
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

        public int Quantite
        {
            get => _bonbon.Quantite;
            set
            {
                if (_bonbon.Quantite != value)
                {
                    _bonbon.Quantite = value;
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
    }
}
