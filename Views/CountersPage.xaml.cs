namespace Counter.Views;

public partial class CountersPage : ContentPage
{
	string _fileName = Path.Combine(FileSystem.AppDataDirectory, "counters.txt");
    public CountersPage()
	{
		InitializeComponent();

        if(File.Exists(_fileName))
        {
            CountersName.Text = File.ReadAllText(_fileName);
        }
	}

    private void AddNewCounterClicked(object sender, EventArgs e)
    {
        File.WriteAllText(_fileName, CountersName.Text);



        CountersName.Text = string.Empty;
    }
}