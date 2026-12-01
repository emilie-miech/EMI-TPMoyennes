using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HNI_TPmoyennes
{
    internal class Classe
    {
        public Classe(string nom_classe) 
        {
            
        }

        public List<string> eleves = new List<string>();
        public List<string> matieres = new List<string>();

        public void ajouterEleve(string prenom, string nom)
        {
            eleves.Add(prenom);
            eleves.Add(nom);
        }

        public void ajouterMatiere(string nom_matiere)
        {
            matieres.Add(nom_matiere);
        }

        public void ajouterNote(int m, float n)
        {
           
        }

    }
}
