using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Biblio
{
    public class Livre
    {
        private string titre;
        private string auteur;
        private string resume;
        private int prix;
        private string image;
        private int idCat;
        public string Titre { get => titre; set => titre = value; }
        public string Auteur { get => auteur; set => auteur = value; }
        public string Resume { get => resume; set => resume = value; }
        public int Prix { get => prix; set => prix = value; }
        public string Image { get => image; set => image = value; }
        public int IdCat { get => idCat; set => idCat = value; }
        public Livre(string titre, string auteur, string resume, int prix, string image, int idCat)
        {
            this.titre = titre;
            this.auteur = auteur;
            this.resume = resume;
            this.prix = prix;
            this.image = image;
            this.idCat = idCat;
            IdCat = idCat;
        }
    }
}

