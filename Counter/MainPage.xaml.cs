namespace Counter;
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        if (int.TryParse(NumberEntry.Text, out int value))
            NumberEntry.Text = (value + 1).ToString();
    }

    private void OnSubtractClicked(object sender, EventArgs e)
    {
        if (int.TryParse(NumberEntry.Text, out int value))
            NumberEntry.Text = (value - 1).ToString();
    }
}
