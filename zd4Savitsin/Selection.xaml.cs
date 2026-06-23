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
    public partial class Selection : ContentPage
    {
        public Selection()
        {
            InitializeComponent();

            sliderValue.ValueChanged += OnSliderValueChanged;
            pickerOptions.SelectedIndex = 0;
        }

        // Обновление отображения значения слайдера
        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            lblSliderValue.Text = Math.Round(e.NewValue).ToString();
        }

        // Отображение выбранного варианта и значения слайдера
        private void OnShowResultClicked(object sender, EventArgs e)
        {
            string selectedOption = pickerOptions.Items[pickerOptions.SelectedIndex];
            double maxValue = sliderValue.Value;

            lblSelectedOption.Text = $"Выбранный вариант: {selectedOption}";
            lblSliderMax.Text = $"Максимальное значение слайдера: {maxValue:F0}";
            lblDescription.Text = GetDescription(selectedOption);

            resultFrame.IsVisible = true;
        }

        // Получение описания для выбранного варианта
        private string GetDescription(string option)
        {
            switch (option)
            {
                case "Вариант 1 - Стандартный":
                    return "Стандартный режим работы с базовыми функциями";
                case "Вариант 2 - Расширенный":
                    return "Расширенный режим с дополнительными возможностями";
                case "Вариант 3 - Премиум":
                    return "Премиум-режим со всеми доступными функциями";
                default:
                    return "Описание недоступно";
            }
        }
    }
}