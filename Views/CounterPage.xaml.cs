namespace Counter.Views;
public partial class CounterPage : ContentPage
{
	int count = 0;
	public CounterPage()
	{
		InitializeComponent();
	}
    private void OnPlusClicked(object sender, EventArgs e)
    {
        count++;
        CounterLabel.Text = count.ToString();
    }

    private void OnMinusClicked(object sender, EventArgs e)
    {
        count--;
        CounterLabel.Text = count.ToString();
    }
}
