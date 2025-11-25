using Microsoft.Maui.Controls;
using Counter.Models;

namespace Counter;

public partial class MainPage : ContentPage
{
    List<CounterModel> counters = new();

    public MainPage()
    {
        InitializeComponent();
    }


    private void OnAddCounterClicked(object sender, EventArgs e)
    {
        string name = CounterNameEntry.Text;
        if (string.IsNullOrWhiteSpace(name))
            return;

        int startValue = 0;
        int.TryParse(CounterStartValueEntry.Text, out startValue);

        var counter = new CounterModel { Name = name, Value = startValue };
        counters.Add(counter);
        AddCounterToUI(counter);

        CounterNameEntry.Text = "";
        CounterStartValueEntry.Text = "";
    }

    private void AddCounterToUI(CounterModel counter)
    {
        var nameLabel = new Label
        {
            Text = counter.Name,
            FontSize = 18,
            HorizontalOptions = LayoutOptions.Center
        };

        var counterLabel = new Label
        {
            Text = counter.Value.ToString(),
            FontSize = 32,
            HorizontalOptions = LayoutOptions.Center
        };

        var minusButton = new Button { Text = "-", WidthRequest = 60, Margin = 2 };
        var plusButton = new Button { Text = "+", WidthRequest = 60, Margin = 2 };

        minusButton.Clicked += (s, e) =>
        {
            counter.Value--;
            counterLabel.Text = counter.Value.ToString();

        };

        plusButton.Clicked += (s, e) =>
        {
            counter.Value++;
            counterLabel.Text = counter.Value.ToString();

        };

        var layout = new VerticalStackLayout
        {
            Margin = new Thickness(0, 10),
            Padding = 10,
            Children =
            {
                nameLabel,
                counterLabel,
                new HorizontalStackLayout
                {
                    HorizontalOptions = LayoutOptions.Center,
                    Children = { minusButton, plusButton }
                }
            }
        };

        CountersContainer.Children.Add(layout);
    }
}
