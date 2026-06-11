using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Xml.XPath;
using System.Net.Http;
using System.Xml.Linq;

namespace zd4Savitsin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Page2 : ContentPage
    {
        public Page2()
        {
            InitializeComponent();
            myDatePicker.Date = DateTime.Today; // Ставим текущую дату при старте
            USD.Text = "USD: 80 руб.";
            EUR.Text = "EUR: 86 руб.";
        }
    }
}