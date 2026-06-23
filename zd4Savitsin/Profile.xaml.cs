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
    public partial class Profile : ContentPage
    {
        public Profile()
        {
            InitializeComponent();
        }

        // Получение и отображение имени пользователя
        public void SetUserInfo(string userName)
        {
            lblUserName.Text = userName;
        }

        // Переход на третий экран
        private async void OnGoToSelectionClicked(object sender, EventArgs e)
        {
            var carouselPage = Application.Current.MainPage as CarouselPage;
            if (carouselPage != null)
                carouselPage.CurrentPage = carouselPage.Children[2];
        }
    }
}