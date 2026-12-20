using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;

namespace HalloWinUI.ViewModels.Pages
{
    public class ModifierMaisonViewModel : BaseViewModel
    {
        private readonly IMaisonDataProvider _maisonDataProvider;

        private MaisonViewModel _maisonEdit;

        /// <summary>
        /// La maison affichée dans le formulaire.
        /// C'est une copie : si l'utilisateur annule, la maison affichée dans la liste n'est pas modifiée.
        /// </summary>
        public MaisonViewModel MaisonEdit
        {
            get => _maisonEdit;
            set
            {
                if (_maisonEdit != value)
                {
                    _maisonEdit = value;
                    RaisePropertyChanged();
                }
            }
        }

        public ModifierMaisonViewModel(IMaisonDataProvider maisonDataProvider)
        {
            _maisonDataProvider = maisonDataProvider;
            _maisonEdit = new MaisonViewModel(new Maison());
        }

        /// <summary>
        /// Enregistre les modifications de la maison dans la base de données, si le formulaire est valide.
        /// </summary>
        /// <returns>Vrai si la maison a été modifiée, faux si le formulaire contient des erreurs.</returns>
        public bool Enregistrer()
        {
            if (MaisonEdit.validerTout())
            {
                _maisonDataProvider.ModifierMaison(new Maison(MaisonEdit.Adresse, MaisonEdit.CodePostal, MaisonEdit.Ville)
                {
                    Id = MaisonEdit.Id
                });

                return true;
            }
            MaisonEdit = new MaisonViewModel(new Maison());
            return false;
        }
    }
}
