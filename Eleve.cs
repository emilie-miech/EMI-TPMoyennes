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
        public Eleve(string nomClasse, string prenom, string nom)
        {
            this.prenom = prenom;
            this.nom = nom;
            notes = new List<Note>();
        }

        public void ajouterNote(Note nouvelleNote)
        {
            notes.Add(nouvelleNote);
        }


        public float moyenneMatiere(int index)
        {        
            for (int i = 0; i<notes.Count; i++)
            {
                float moyenneMatiere = 0f;
                if (notes[i(0)] =index)
                {
                    moyenneMatiere += ??;
                }
                moyenneMatiere = moyenneMatiere / 5;
                return moyenneMatiere;
            }

        }

            

        public float moyenneGeneral()
        {
            for (int i = 0; i < matieres.Count; i++)
            {
                float moyenneMatiere = 0f;
                return moyenneMatiere;
            }
        }
    }

}

