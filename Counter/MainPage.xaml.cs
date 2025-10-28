namespace Counter;

public partial class MainPage : ContentPage
{
    int counterId = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnAddCounterClicked(object sender, EventArgs e)
    {
        counterId++;
        int currentValue = 0;

        var titleLabel = new Label
        {
            Text = $"Counter #{counterId}",
            FontAttributes = FontAttributes.Bold,
            FontSize = 20,
            HorizontalOptions = LayoutOptions.Center
        };

        var valueLabel = new Label
        {
            Text = currentValue.ToString(),
            FontSize = 32,
            HorizontalOptions = LayoutOptions.Center
        };

        var plusButton = new Button
        {
            Text = "+",
            WidthRequest = 60,
            FontSize = 20
        };

        var minusButton = new Button
        {
            Text = "-",
            WidthRequest = 60,
            FontSize = 20
        };

        plusButton.Clicked += (s, args) =>
        {
            currentValue++;
            valueLabel.Text = currentValue.ToString();
        };

        minusButton.Clicked += (s, args) =>
        {
            currentValue--;
            valueLabel.Text = currentValue.ToString();
        };

        var counterRow = new HorizontalStackLayout
        {
            Spacing = 20,
            HorizontalOptions = LayoutOptions.Center,
            Children = { minusButton, valueLabel, plusButton }
        };

        var counterLayout = new VerticalStackLayout
        {
            Padding = new Thickness(0, 10),
            Children = { titleLabel, counterRow }
        };

        CountersContainer.Children.Add(counterLayout);
    }
}
