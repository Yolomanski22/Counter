namespace Counter;

public partial class MainPage : ContentPage
{
    int counterId = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnAddCounterClicked(object sender, EventArgs e)
    {

        var name = await NameEntryPage.GetNameAsync();

        if (name is null)
            return;

        counterId++;
        int currentValue = 0;

        var titleLabel = new Label
        {
            Text = string.IsNullOrWhiteSpace(name) ? $"Counter #{counterId}" : name,
            FontAttributes = FontAttributes.Bold,
            FontSize = 20,
            HorizontalOptions = LayoutOptions.Center
        };

        var valueEntry = new Entry
        {
            Text = currentValue.ToString(),
            FontSize = 32,
            WidthRequest = 100,
            HorizontalOptions = LayoutOptions.Center,
            HorizontalTextAlignment = TextAlignment.Center,
            Keyboard = Keyboard.Numeric
        };

        valueEntry.TextChanged += (s, args) =>
        {
            var newText = args.NewTextValue ?? string.Empty;
            if (int.TryParse(newText, out var parsed))
            {
                currentValue = parsed;
            }
            else if (string.IsNullOrWhiteSpace(newText))
            {
                currentValue = 0;
                if (valueEntry.Text != "0")
                    valueEntry.Text = "0";
            }
            else
            {

                if (valueEntry.Text != currentValue.ToString())
                    valueEntry.Text = currentValue.ToString();
            }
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
            valueEntry.Text = currentValue.ToString();
        };

        minusButton.Clicked += (s, args) =>
        {
            currentValue--;
            valueEntry.Text = currentValue.ToString();
        };

        var counterRow = new HorizontalStackLayout
        {
            Spacing = 20,
            HorizontalOptions = LayoutOptions.Center,
            Children = { minusButton, valueEntry, plusButton }
        };

        var counterLayout = new VerticalStackLayout
        {
            Padding = new Thickness(0, 10),
            Children = { titleLabel, counterRow }
        };

        CountersContainer.Children.Add(counterLayout);
    }
}
