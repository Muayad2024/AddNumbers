namespace AddNumbers
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }



        private void Button_Clicked(object sender, EventArgs e)
        {
            if (int.TryParse(firstNumber.Text, out int firstNumberInt))
            {

            }
            else
            {
                Console.WriteLine("please enter a number");
            }

            if (int.TryParse(seconsNumber.Text, out int secondNumberInt))
            {
            }
            else
            {
                Console.WriteLine("please enter a number");
            }
            int result = firstNumberInt + secondNumberInt;
            Result.Text = Convert.ToString(result);


        }

    }
}
