namespace BMICalcApp;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}
    string choice = "Male";

    private void TapMale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Male";
        FrameMale.BorderColor = Color.FromArgb("#0a0e29");
        FrameFemale.BorderColor = Color.FromArgb("#fdfdfd");
    }

    private void TapFemale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Female";
        FrameFemale.BorderColor = Color.FromArgb("#0a0e29");
        FrameMale.BorderColor = Color.FromArgb("#fdfdfd");
    }

    private void BtnCalculate_Clicked(object sender, EventArgs e)
        {
            double height = SliderHeight.Value;
            double weight = SliderWeight.Value;
    
            double bmi = weight * 703 / (height * height);
    
            string category = "";
            string recommendations = "";

        if (bmi < 18.5)
        {
            category = "Underweight";
            recommendations = "- Increase calorie intake with nutrient-rich foods.\n- Incorporate strength training.";
        }
        else if (bmi < 25)
        {
            category = "Normal weight";
            recommendations = "- Maintain a balanced diet.\n- Stay physically active.";
        }
        else if (bmi < 30)
        {
            category = "Overweight";
            recommendations = "- Focus on portion control.\n- Engage in regular aerobic exercises.";
        }
        else
        {
            category = "Obesity";
            recommendations = "- Consult a doctor.\n- Start with low-impact exercises.";
        }

        DisplayAlert("BMI Results",
            $"Gender: {choice}\n" +
            $"BMI: {bmi:F1}\n" + 
            $"Status: {category}\n\n" +
            $"Recommendations:\n{recommendations}", "OK");
    }

}