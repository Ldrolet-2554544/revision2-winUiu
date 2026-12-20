using HalloWinUI.Data.Models;
using System;

namespace HalloWinUI.ViewModels
{
    public class MaisonVisiteeViewModel : BaseViewModel
    {
        private readonly Maison _maison;

        public MaisonVisiteeViewModel(Maison maison, DateTime dateVisite)
        {
            _maison = maison;
            DateVisite = dateVisite;
        }

        public int Id => _maison.Id;

        public string Adresse => _maison.Adresse;

        public DateTime DateVisite { get; }

        public string DateVisiteFormatee => DateVisite.ToString("dd-MM-yyyy à HH:mm");

        public bool EstSignalee => _maison.EstSignalee;

        public string StatutTexte => _maison.EstSignalee ? "Signalée" : "Sécuritaire";

        /// <summary>
        /// Couleurs foncées : contraste d'au moins 4,5:1 sur un fond clair
        /// </summary>
        public string StatutCouleur => _maison.EstSignalee ? "#C42B1C" : "#0F7B0F";
    }
}
