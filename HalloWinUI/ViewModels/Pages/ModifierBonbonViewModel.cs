using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HalloWinUI.ViewModels.Pages
{
    /// <summary>
    /// ViewModel du formulaire d'ajout et de modification d'un bonbon
    /// </summary>
    public class ModifierBonbonViewModel : BaseViewModel
    {
        private readonly IBonbonDataprovider _bonbonDataProvider;

        /// <summary>
        /// Valeurs de l'enum pour le ComboBox de la catégorie
        /// </summary>
        public List<CategorieBonbon> CategoriesDisponibles { get; } =
            Enum.GetValues(typeof(CategorieBonbon)).Cast<CategorieBonbon>().ToList();

        private BonbonViewModel _bonbonEdit;

        /// <summary>
        /// Le bonbon affiché dans le formulaire.
        /// En modification, c'est une copie : si l'utilisateur annule, le bonbon de la liste n'est pas modifié.
        /// </summary>
        public BonbonViewModel BonbonEdit
        {
            get => _bonbonEdit;
            set
            {
                if (_bonbonEdit != value)
                {
                    _bonbonEdit = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(EstAjout));
                    RaisePropertyChanged(nameof(Titre));
                }
            }
        }

        /// <summary>
        /// Vrai si le formulaire sert à ajouter un nouveau bonbon (il n'a pas encore d'Id)
        /// </summary>
        public bool EstAjout => BonbonEdit.Id == 0;

        /// <summary>
        /// Titre de la page selon le mode (ajout ou modification)
        /// </summary>
        public string Titre => EstAjout ? "Ajouter un bonbon" : "Modifier un bonbon";

        public ModifierBonbonViewModel(IBonbonDataprovider bonbonDataProvider)
        {
            _bonbonDataProvider = bonbonDataProvider;
            _bonbonEdit = new BonbonViewModel(new Bonbon());
        }

        /// <summary>
        /// Prépare le formulaire pour l'ajout d'un nouveau bonbon dans une maison
        /// </summary>
        /// <param name="maisonId">Id de la maison qui proposera le bonbon</param>
        public void PreparerAjout(int maisonId)
        {
            BonbonEdit = new BonbonViewModel(new Bonbon { MaisonId = maisonId, Quantite = 1 });
        }

        /// <summary>
        /// Prépare le formulaire pour la modification d'un bonbon, en travaillant sur une copie
        /// </summary>
        /// <param name="bonbon">Le bonbon à modifier</param>
        public void PreparerModification(BonbonViewModel bonbon)
        {
            BonbonEdit = new BonbonViewModel(bonbon.CreerCopie());
        }

        /// <summary>
        /// Enregistre le bonbon dans la base de données : ajout s'il est nouveau, sinon modification.
        /// </summary>
        /// <returns>Vrai si le bonbon a été enregistré</returns>
        public bool Enregistrer()
        {
            // TODO Q14 : enregistrer seulement si le formulaire est valide

            Bonbon bonbon = BonbonEdit.CreerCopie();


            if (!BonbonEdit.validerTout())
            {
                return false;
            }
            else if (EstAjout)
            {
                _bonbonDataProvider.AjouterBonbon(bonbon);
            }
            else
            {
                _bonbonDataProvider.ModifierBonbon(bonbon);
            }

            return true;
        }
    }
}
