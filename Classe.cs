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
        public List<float> listMoyClasse = new List<float>();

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

            if (eleves.Count > 0)
            {
                float moyenne = 0.00f;
                int nbEleves = 0;
                foreach (Matiere matiere in matieres)
                {
                    for (int i = 0; i < eleves.Count; i++)
                    {
                        moyenne += eleves[i].moyenneMatiere(index);
                        nbEleves++;
                    }
                    moyenne = nbEleves > 0 ? moyenne / nbEleves : 0;
                    listMoyClasse.Add(moyenne);
                }
                
            }
            
            return listMoyClasse[index];
        }
            
        

        public float moyenneGeneral()
        {
            float moyenneGeneral = 0.00f;
            for (int i = 0; i < listMoyClasse.Count; i++)
            {
                moyenneGeneral += listMoyClasse[i];
            }
            moyenneGeneral = listMoyClasse.Count > 0 ? moyenneGeneral / listMoyClasse.Count : 0;
            return moyenneGeneral;
        }

    }
}
