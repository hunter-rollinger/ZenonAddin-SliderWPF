using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_Slider
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class WPF_Slider : UserControl
    {
        public int SliderValue
        {
            get 
            { 
                return (int)GetValue(SliderValueDependencyProperty); 
            }
            set 
            { 
                SetValue(SliderValueDependencyProperty, value);
            }
        }

        public static readonly DependencyProperty SliderValueDependencyProperty = DependencyProperty.Register("SliderValue", typeof(int), typeof(WPF_Slider),
                                                       new FrameworkPropertyMetadata(100, new PropertyChangedCallback(onSliderValueDependencyProperyChanged)));

        private static void onSliderValueDependencyProperyChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
        {
            WPF_Slider control = source as WPF_Slider;
            if(control != null)
            {
                try
                {
                    control.SliderValue = (int)e.NewValue;
                }
                catch (Exception) { }
            }
        }

        public WPF_Slider()
        {
            InitializeComponent();
            sliderControl.DataContext = this;
            sliderControl.ValueChanged += onSliderChanged;
            sliderControl.Value = SliderValue;
            sliderControl.Tag = SliderValue.ToString();
        }

        private void onSliderChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            sliderControl.Tag = ((int)sliderControl.Value).ToString();
            try
            {
                SliderValue = (int)sliderControl.Value;
            }
            catch (Exception) { }
        }
    }
}
