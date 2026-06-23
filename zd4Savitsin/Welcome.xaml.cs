using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zd4Savitsin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Welcome : ContentPage
    {
        public Welcome()
        {
            InitializeComponent();
        }
        // Проверка заполнения полей и управление кнопкой Sign In
        private void OnEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            bool isNameFilled = !string.IsNullOrWhiteSpace(txtName.Text);
            bool isPasswordFilled = !string.IsNullOrWhiteSpace(txtPassword.Text);

            SignIn.IsEnabled = isNameFilled && isPasswordFilled;

            if (SignIn.IsEnabled)
                SignIn.StyleClass = new[] { "welcome-button" };
            else
                SignIn.StyleClass = new[] { "welcome-button-disabled" };
        }

        // Переход на второй экран с передачей имени пользователя
        private async void OnSignInClicked(object sender, EventArgs e)
        {
            string userName = txtName.Text;

            var carouselPage = Application.Current.MainPage as CarouselPage;
            if (carouselPage != null)
            {
                var profilePage = carouselPage.Children[1] as Profile;
                if (profilePage != null)
                    profilePage.SetUserInfo(userName);

                carouselPage.CurrentPage = carouselPage.Children[1];
            }
        }
    }
}