using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using EGGtCSPlatform.ViewModels.Pages;

namespace EGGtCSPlatform.ValueConverters;

public sealed class PageContentMarginConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            EnvelopeStimulationPageViewModel => default(Thickness),
            ElectrodeConfigurationPageViewModel or PictureNamingPageViewModel => new Thickness(0, 3, 0, 0),
            _ => new Thickness(0, 47, 0, 0),
        };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
