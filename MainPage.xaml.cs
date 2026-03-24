using Newtonsoft.Json;
namespace Projet_Biblio
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            loadFromAPI(); 
        }

       

        private void ToolbarItem_Clicked(System.Object sender, System.EventArgs e)
        {

        }
        public async void loadFromAPI()
        {
            HttpClient client = new HttpClient();

            var restURL = "http://localhost:5089/Categorie"
;

            client.BaseAddress = new Uri(restURL);

            HttpResponseMessage response = await client.GetAsync(restURL);

            var content = await response.Content.ReadAsStringAsync();

            var Items = JsonConvert.DeserializeObject<List<Categorie>>(content);

            lv.ItemsSource = Items;
        }

        private async void lv_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem == null)
                return;

            var c = e.SelectedItem as Categorie;

            await Navigation.PushAsync(new LivrePage(c));

            ((ListView)sender).SelectedItem = null;
        }



    }
}


