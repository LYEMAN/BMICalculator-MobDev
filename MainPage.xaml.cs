namespace MauiApp1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(HeightEntry.Text, out double height) &&
            double.TryParse(WeightEntry.Text, out double weight) &&
            height > 0)
        {
            double bmi = weight / (height * height);

            string category;

            if (bmi < 18.5)
            {
                category = "Underweight";
                ResultLabel.TextColor = Colors.Yellow;
            }
            else if (bmi < 25)
            {
                category = "Normal weight";
                ResultLabel.TextColor = Colors.Green;
            }
            else if (bmi < 30)
            {
                category = "Overweight";
                ResultLabel.TextColor = Colors.Yellow;
            }
            else
            {
                category = "Obese";
                ResultLabel.TextColor = Colors.Red;
            }

            ResultLabel.Text = $"BMI: {bmi:F2}\n{category}";
        }
        else
        {
            ResultLabel.Text = "Please enter valid values";
            ResultLabel.TextColor = Colors.Black;
        }
    }
}