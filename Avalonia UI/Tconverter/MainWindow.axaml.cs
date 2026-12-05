using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Diagnostics;
using System.Xml;

namespace Tconverter;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void on_Input(Object? sender, RoutedEventArgs e)
    {
        if(float.TryParse(Celsius.Text, out float C))
        {
            float F = C * (9.0f/5.0f) + 32.0f;
            Fahrenheit.Text = F.ToString("0.0");
        }
        else
        {
            Fahrenheit.Text = "0";
            Celsius.Text = " ";
        }
    }
    
    /*private void Button_OnClick(Object? sender, RoutedEventArgs e)
    {
        if(float.TryParse(Celsius.Text, out float C))
        {
            float F = C * (9.0f/5.0f) + 32.0f;
            Fahrenheit.Text = F.ToString("0.0");
        }
        else
        {
            Fahrenheit.Text = "0";
            Celsius.Text = "0";
        }
    }*/
}