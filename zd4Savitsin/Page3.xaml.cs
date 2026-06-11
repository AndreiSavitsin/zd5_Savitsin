using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.StyleSheets;
using Xamarin.Forms.Xaml;

namespace zd4Savitsin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Page3 : ContentPage
    {
        public Page3()
        {
            InitializeComponent();

            using (var reader = new System.IO.StringReader("^contentpage { background-color: lightgray; }"))
            {
                this.Resources.Add(StyleSheet.FromReader(reader));
            }
        }
    }
}