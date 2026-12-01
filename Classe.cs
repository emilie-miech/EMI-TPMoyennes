using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HNI_TPmoyennes
{
    internal class Classe
    {
        public string nomClasse { get; set; }
        public List<Eleve> eleves;
        public List<Matiere> matieres;

        public Classe(string nomClasse) 
        {
            this.nomClasse = nomClasse;
            eleves = new List<Eleve>();
            matieres = new List<Matiere>();
        }


        public void ajouterEleve(string prenom, string nom)
        {
            Eleve nouvelEleve = new Eleve(prenom, nom);
            eleves.Add(nouvelEleve);
        }

        public void ajouterMatiere(string nomMatiere)
        {
            Matiere nouvelleMatiere = new Matiere(nomMatiere);
            matieres.Add(nouvelleMatiere);
        }

        public float moyenneMatiere(int index)
        {
            float moyenneMatiere = 0f;
            return moyenneMatiere;
        }

        public float moyenneGeneral()
        {
            float moyenneGeneral = 0f;
            return moyenneGeneral;
        }

    }
}
