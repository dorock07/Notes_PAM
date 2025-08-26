namespace ProjectNotesAula03
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        string caminho = Path.Combine(FileSystem.AppDataDirectory,"arquivo");

        public MainPage()
        {
            InitializeComponent();
            if (File.Exists(caminho)) { 
                CaixaEditor.Text = File.ReadAllText(caminho);

            }
        }

        private void SalvarBtn_Clicked(object sender, EventArgs e)
        {
            string conteudo = CaixaEditor.Text;
            File.WriteAllText(caminho, conteudo);
            DisplayAlert("Arquivo Salvo", $"Arquivo {Path.GetFileName(caminho)} salvo com sucesso {caminho}", "OK");
            
        }

        private void ApagarBtn_Clicked(object sender, EventArgs e)
        {
            CaixaEditor.Text = String.Empty;
            if (File.Exists(caminho)) 
            {
                File.Delete(caminho);
                DisplayAlert("Arquivo apagado", "Arquivo apagado com sucesso", "OK");
            }
            else
            DisplayAlert("Arquivo apagado", "Arquivo não existe", "OK");
        }
    }

}
