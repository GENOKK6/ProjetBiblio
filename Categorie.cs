using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Biblio
{
    public class Categorie
    {

        public int IdCat { get; set; }
        public string Titre { get; set; }
        public int Count { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }

        public Categorie() { }

        public Categorie(int idCat, string titre, int count, string description, string image)
        {
            IdCat = idCat;
            Titre = titre;
            Count = count;
            Description = description;
            Image = image;
        }
    }
}

