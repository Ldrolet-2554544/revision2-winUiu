using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HalloWinUI.ViewModels.Pages
{
    public class MainMaisonsViewModel : BaseViewModel
    {
        private readonly IMaisonDataProvider _maisonDataProvider;

        public ObservableCollection<MaisonViewModel> Maisons { get; } = new ObservableCollection<MaisonViewModel>();

        // Valeurs de l'enum pour le ComboBox du filtre
        public List<FiltreMaisonStatut> FiltresDisponibles { get; } =
            Enum.GetValues(typeof(FiltreMaisonStatut)).Cast<FiltreMaisonStatut>().ToList();

        private FiltreMaisonStatut _filtreStatut = FiltreMaisonStatut.Toutes;
        public FiltreMaisonStatut FiltreStatut
        {
            get => _filtreStatut;
            set
            {
                if (_filtreStatut != value)
                {
                    _filtreStatut = value;
                    RaisePropertyChanged();
                    ChargerMaisons();
                }
            }
        }

        private MaisonViewModel _nouvelleMaison;

        /// <summary>
        /// La maison du formulaire d'ajout
        /// </summary>
        public MaisonViewModel NouvelleMaison
        {
            get => _nouvelleMaison;
            set
            {
                if (_nouvelleMaison != value)
                {
                    _nouvelleMaison = value;
                    RaisePropertyChanged();
                }
            }
        }

        private MaisonViewModel? _maisonSelectionnee;
        public MaisonViewModel? MaisonSelectionnee
        {
            get => _maisonSelectionnee;
            set
            {
                if (_maisonSelectionnee != value)
                {
                    _maisonSelectionnee = value;
                    RaisePropertyChanged();
                }
            }
        }

        public MainMaisonsViewModel(IMaisonDataProvider maisonDataProvider)
        {
            _maisonDataProvider = maisonDataProvider;
            _nouvelleMaison = new MaisonViewModel(new Maison());

        }
        /// <summary>
        /// Charge les maisons de l'app et lis le nombre de bonbons
        /// </summary>
        public void ChargerMaisons()
        {
            Maisons.Clear();
            List<Maison> maisons = _maisonDataProvider.GetMaisons(FiltreStatut);

            foreach (Maison maison in maisons)
            {
                // TODO: Quantité totale de bonbons de la maison

                MaisonViewModel maisonModel = new MaisonViewModel(maison);

                
                maisonModel.NombreBonbon = _maisonDataProvider.NombreBonbonsMaison(maison.Id);

                Maisons.Add(maisonModel);


            }
        }

        public void AjouterMaison()
        {
            if (NouvelleMaison.validerTout())
            {
                _maisonDataProvider.AjouterMaison(new Maison(NouvelleMaison.Adresse, NouvelleMaison.CodePostal, NouvelleMaison.Ville)
                {
                    Id = NouvelleMaison.Id
                });

            }
            NouvelleMaison = new MaisonViewModel(new Maison());
            this.ChargerMaisons();

        }

        public void SupprimerMaison()
        {
            if (MaisonSelectionnee == null)
            {
                return;
            }

            _maisonDataProvider.SupprimerMaison(MaisonSelectionnee.Id);
            ChargerMaisons();
        }

        /// <summary>
        /// Enregistre dans la base de données le statut signalé (ou non) d'une maison
        /// </summary>
        /// <param name="maison">La maison dont la case Signaler a été cochée ou décochée</param>
        public void EnregistrerSignalement(MaisonViewModel maison)
        {
            _maisonDataProvider.MettreAJourSignalement(maison.Id, maison.EstSignalee);
            ChargerMaisons();
        }
    }
}