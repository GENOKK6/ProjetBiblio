using Newtonsoft.Json;

namespace Projet_Biblio;

public partial class LivrePage : ContentPage
{
    Categorie categorie;

    public LivrePage(Categorie c)
    {
        InitializeComponent();
        categorie = c;
     

        Title = c.Titre;

        LoadFromAPI(c.IdCat);
    }

    public async void LoadFromAPI(int IdCat)
    {
        HttpClient client = new HttpClient();

        var restURL = "http://localhost:5089/Livre"
;
        client.BaseAddress = new Uri(restURL);

        HttpResponseMessage response = await client.GetAsync(restURL);
        var content = await response.Content.ReadAsStringAsync();

        var Items = JsonConvert.DeserializeObject<List<Livre>>(content);

       
        Items = Items.Where(livre => livre.IdCat == IdCat).ToList();

        lvLivres.ItemsSource = Items;
        if(Items.Count == 0)
        {
            vide.IsVisible = true;
        }

        
    }


}

