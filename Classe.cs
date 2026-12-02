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
        public List<string> matieres { get; set; }
        public List<float> listMoyClasse = new List<float>();

        public Classe(string nomClasse) 
        {
            this.nomClasse = nomClasse;
            eleves = new List<Eleve>();
            matieres = new List<string>();
        }


        public void ajouterEleve(string prenom, string nom)
        {
            Eleve nouvelEleve = new Eleve(prenom, nom, matieres);
            eleves.Add(nouvelEleve);
        }

        public void ajouterMatiere(string nomMatiere)
        {
            string nouvelleMatiere = new string(nomMatiere);
            matieres.Add(nouvelleMatiere);
        }

        public float moyenneMatiere(int index)
        {
            float moyenne = 0f;
            if (eleves.Count > 0)
            {            
                for (int i = 0; i < eleves.Count; i++)
                {
                     moyenne += eleves[i].moyenneMatiere(index);
                }
                moyenne = moyenne / eleves.Count;                
            }        
            return MathF.Round(moyenne, 2);
        }
            

        public float moyenneGeneral()
        {
            float moyenneGeneral = 0f;
            if (matieres.Count > 0)
            {
                for (int i = 0; i < matieres.Count; i++)
                {
                    moyenneGeneral += moyenneMatiere(i);
                }
                moyenneGeneral = moyenneGeneral / matieres.Count;
            }
            return MathF.Round(moyenneGeneral, 2);
        }

    }
}