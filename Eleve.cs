using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HNI_TPmoyennes
{
    internal class Eleve
    {
        public string prenom { get; set; }
        public string nom { get; set; }
        public List<Note> notes;
        List<float> listeMoyEleve = new List<float>();

        public Eleve(string prenom, string nom)
        {
            this.prenom = prenom;
            this.nom = nom;
            notes = new List<Note>();
        }

        public void ajouterNote(Note nouvelleNote)
        {
            notes.Add(nouvelleNote);
        }

        //Methode qui calcule toutes les moyennes d'un élève et les stocke dans une liste
        //Retourne la moyenne de la matière correspondant à l'index passé en paramètre
        public float moyenneMatiere(int index)
        {

            if (notes.Count > 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    float moyenne = 0.00f;
                    int nbNotes = 0;
                    foreach (Note n in notes)
                    {
                        if (n.matiere == i)
                        {
                            moyenne += n.note;
                            nbNotes++;
                        }
                    }
                    moyenne = nbNotes > 0 ? moyenne / nbNotes : 0;
                    listeMoyEleve.Add(moyenne);
                }

            }
            return MathF.Round(listeMoyEleve[index], 2);
        }


        //Méthode calculant la moyenne générale d'un élève
        public float moyenneGeneral()
        {
            float moyenneGeneral = 0.00f;
            for (int i = 0; i < listeMoyEleve.Count; i++)
            {
                moyenneGeneral += listeMoyEleve[i];
            }
            moyenneGeneral = listeMoyEleve.Count > 0 ? moyenneGeneral / listeMoyEleve.Count : 0;
            return MathF.Round(moyenneGeneral, 2);
        }
    }

}

