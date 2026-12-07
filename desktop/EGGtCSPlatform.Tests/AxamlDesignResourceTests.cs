using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Xunit;

namespace EGGtCSPlatform.Tests;

public sealed class AxamlDesignResourceTests
{
    private static readonly Regex HexColor = new(
        @"(?<![\w#])#(?:[0-9A-Fa-f]{8}|[0-9A-Fa-f]{6}|[0-9A-Fa-f]{4}|[0-9A-Fa-f]{3})(?!\w)"
    );
    private static readonly Regex ElectrodeColorResource = new(
        @"\bProduct(?:Color)?(?:Selected|Good)\b"
    );

    // 单次使用的原有色值。每行记录文件和允许保留的一次性字面值。
    private const string ExistingColors = """
        Controls/Button.axaml #C2E7B0 #F0F9EB #F5DAB1 #FBC4C4 #FDF6EC
        Controls/ComboBox.axaml #24334155
        Controls/DateSelectionPicker.axaml #AAB7CC
        Controls/EegWaveformChannel.axaml #91A0B4
        Controls/ElectrodePoint.axaml #40685FB7 #504148C5 #70303BD3 #804148C5
        Controls/ElectrodeThemes.axaml #400018CC
        Controls/ExperimentConfigurationDialog.axaml #E8EFF7
        Controls/ExperimentRunCompactButtonTheme.axaml #53627A #E5EAF2
        Controls/ExperimentRunCompactComboBoxItemTheme.axaml #3B4C63
        Controls/FormInput.axaml #4F607D
        Controls/HistoryControlThemes.axaml #1F6885B3 #BAC4D3
        Controls/ImpedanceStatusItem.axaml #1A2B4166 #C6CDDA
        Controls/ImpedanceStatusList.axaml #1E2633 #FFF8F7
        Controls/IndexFeatureCard.axaml #596885B3 #EEF3FB
        Controls/Label.axaml #909399
        Controls/RunModeSelector.axaml #D9E5F4
        Controls/StimulusButtonSpinnerTheme.axaml #E3E8F0
        Controls/StimulusNumericInput.axaml #33405A #D7E0ED
        Controls/StimulusOverviewCard.axaml #17AE00B4
        Controls/StimulusSliderThumbTheme.axaml #26051F48

        Controls/WaveformSettingsFlyout.axaml #260C1B33 #A2ADBB #D15353 #DDE5EF #EEF1F5
        Views/ApplicationUpdateWindow.axaml #3E4F65 #D9DFEA #FCFDFF #FFF1F1
        Views/CommunicationDebugWindow.axaml #1D2432 #283449 #293447 #2B3546 #6EE7B7 #94A3B8 #DCE3EE #E2E8F0 #FBBF24
        Views/ConfirmDialogView.axaml #F1F3F7
        Views/DeviceConnectionDialogView.axaml #1AE91919 #E4E8F0 #F2F4F8
        Views/LoginWindow.axaml #1E2531 #2CDBF6 #3845FB #ACF53D #C73F4A #D1FFFFFF #F5F8FE
        Views/Pages/DeviceConnectionPageView.axaml #14283B18 #20283B22 #258A5B #2B3150 #2EAD70 #44546A #5A4BD8 #C7ECD9 #DDD9FA #E05252 #E7F7EF #F8F7FF #FFF2F2
        Views/Pages/ElectrodeConfigurationPageView.axaml #BFFFFFFF #D1D5DB #E0E7F2 #FF543D
        Views/Pages/EnvelopeStimulationPageView.axaml #31A46A #32A269 #78C5FB #FF704D
        Views/Pages/IndexView.axaml #B6C2D3 #F4F6FC
        Views/Pages/PictureNamingPageView.axaml #226885B3 #237246 #279D61 #555C67 #777E89 #8B9098 #B72B33 #B94232 #D9E1EF #FFF0ED
        Views/Pages/SpeechExperimentResultsPageView.axaml #DB493C
        Views/Pages/SpeechTrainingStyles.axaml #E0E7F4 #E6000000
        Views/Pages/StartExperimentPageView.axaml #30000000 #D7E2F2
        Views/Pages/ToleranceTestPageView.axaml #36A16D #7B8EAB #E1EAF8 #E5EDF8 #FFF0EB
        Views/SingleInstanceWindow.axaml #252C3A
        Views/SingleStimulusExperimentDialogView.axaml #0D9536F3
        Views/SpeechEndDialogView.axaml #E51C23
        Views/ToleranceSubjectDialogView.axaml #232B39
        """;

    [Fact]
    public void FontSizesUseDynamicResources()
    {
        var violations = new List<string>();
        foreach (var (path, document) in LoadMarkup())
        {
            foreach (var element in document.Descendants())
            {
                foreach (var attribute in element.Attributes().Where(a =>
                    PropertyName(a.Name.LocalName) == "FontSize"
                ))
                    Check(attribute, attribute.Value);

                if (PropertyName(element.Name.LocalName) == "FontSize")
                    Check(element, element.Value);

                if (
                    element.Name.LocalName == "Setter"
                    && PropertyName((string?)element.Attribute("Property") ?? "") == "FontSize"
                )
                    Check(
                        element,
                        (string?)element.Attribute("Value")
                            ?? element.Elements().FirstOrDefault()?.Value
                            ?? ""
                    );
            }

            void Check(XObject node, string value)
            {
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    violations.Add($"{Location(path, node)} FontSize={value.Trim()}");
            }
        }

        Assert.True(
            violations.Count == 0,
            "请将固定字号改为 {DynamicResource FontSize…}，资源的标准字号应与原数值一致。"
                + Environment.NewLine
                + string.Join(Environment.NewLine, violations)
        );
    }

    [Fact]
    public void PageColorsUseDesignResources()
    {
        var allowed = new HashSet<(string Path, string Color)>();
        foreach (var line in ExistingColors.Split('\n'))
        {
            var parts = line.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
            );
            foreach (var color in parts.Skip(1))
                allowed.Add((parts[0], color.ToUpperInvariant()));
        }

        var violations = new List<string>();
        foreach (var (path, document) in LoadMarkup())
        {
            if (path == "DesignSystem/DesignTokens.axaml")
                continue;

            foreach (var element in document.Descendants())
            {
                if (
                    path == "App.axaml"
                    && element.AncestorsAndSelf().Any(node =>
                        node.Name.LocalName == "Application.Resources"
                    )
                )
                    continue;

                foreach (var attribute in element.Attributes())
                {
                    var property = attribute.Name.LocalName;
                    if (element.Name.LocalName == "Setter" && property == "Value")
                        property = (string?)element.Attribute("Property") ?? property;
                    if (IsColorProperty(property))
                        Check(attribute, attribute.Value);
                }

                var elementProperty = element.Name.LocalName == "Setter.Value"
                    ? (string?)element.Parent?.Attribute("Property") ?? element.Name.LocalName
                    : element.Name.LocalName;
                if (IsColorProperty(elementProperty))
                    Check(
                        element,
                        string.Concat(element.Nodes().OfType<XText>().Select(text => text.Value))
                    );
            }

            void Check(XObject node, string value)
            {
                foreach (Match match in HexColor.Matches(value))
                {
                    if (!allowed.Remove((path, match.Value.ToUpperInvariant())))
                        violations.Add($"{Location(path, node)} {match.Value}");
                }
            }
        }

        Assert.True(
            violations.Count == 0,
            "请用 DesignTokens.axaml 中的同色资源，或在那里补充符合用途的颜色资源，再改为引用。"
                + Environment.NewLine
                + string.Join(Environment.NewLine, violations)
        );
        Assert.True(
            allowed.Count == 0,
            "以下原有色值已迁移，请从 ExistingColors 中移除对应条目。"
                + Environment.NewLine
                + string.Join(Environment.NewLine, allowed.Select(item => $"{item.Path} {item.Color}"))
        );
    }

    [Fact]
    public void FluentThemeUsesProductAccentInBothVariants()
    {
        XNamespace xaml = "http://schemas.microsoft.com/winfx/2006/xaml";
        var app = LoadMarkup().Single(item => item.Path == "App.axaml").Document;
        var palettes = app.Descendants()
            .Where(element =>
                element.Name.LocalName == "ColorPaletteResources"
                && element.Parent?.Name.LocalName == "FluentTheme.Palettes"
            )
            .ToDictionary(element => (string)element.Attribute(xaml + "Key")!);

        foreach (var variant in new[] { "Light", "Dark" })
        {
            Assert.True(palettes.TryGetValue(variant, out var palette), $"请配置 {variant} 的 Fluent 强调色。");
            Assert.Equal("{StaticResource ProductColorPrimary}", (string?)palette.Attribute("Accent"));
        }
    }

    [Fact]
    public void ElectrodeSelectionAndGoodImpedanceColorsAreReservedForTheirSemanticRoles()
    {
        var violations = new List<string>();
        foreach (var (path, document) in LoadMarkup())
        {
            if (path == "DesignSystem/DesignTokens.axaml")
                continue;

            foreach (var element in document.Descendants())
            {
                var selector = (string?)element.Parent?.Attribute("Selector");
                if (
                    (path == "Controls/ElectrodePoint.axaml" && selector?.StartsWith("^:good") == true)
                    || (path == "Controls/ImpedanceStatusItem.axaml"
                        && selector is "^:blue-stimulus /template/ TextBlock#RoleLabel"
                            or "^:good /template/ Ellipse#QualityDot"
                            or "^:good /template/ TextBlock#QualityLabel")
                    || (path == "Controls/ImpedanceLegend.axaml"
                        && element.Name.LocalName == "Ellipse")
                )
                    continue;

                foreach (var attribute in element.Attributes().Where(a => ElectrodeColorResource.IsMatch(a.Value)))
                    violations.Add($"{Location(path, attribute)} {attribute.Value}");
                foreach (var content in element.Nodes().OfType<XText>().Where(t => ElectrodeColorResource.IsMatch(t.Value)))
                    violations.Add($"{Location(path, content)} {content.Value.Trim()}");
            }
        }

        Assert.True(
            violations.Count == 0,
            "普通控件请使用 ProductPrimary 及其状态令牌。点位选中、极性和良好阻抗才可使用亮蓝。"
                + Environment.NewLine
                + string.Join(Environment.NewLine, violations)
        );
    }

    [Fact]
    public void AppOverridesSystemAccentPaletteAndInteractiveFluentResources()
    {
        XNamespace xaml = "http://schemas.microsoft.com/winfx/2006/xaml";
        var app = LoadMarkup().Single(item => item.Path == "App.axaml").Document;
        Assert.Equal("Light", (string?)app.Root?.Attribute("RequestedThemeVariant"));

        var tokens = LoadMarkup()
            .Single(item => item.Path == "DesignSystem/DesignTokens.axaml")
            .Document.Descendants()
            .Select(element => (string?)element.Attribute(xaml + "Key"))
            .Where(key => !string.IsNullOrEmpty(key))
            .ToHashSet(StringComparer.Ordinal);

        var staticResources = app.Descendants()
            .Where(element => element.Name.LocalName == "StaticResource")
            .ToDictionary(
                element => (string)element.Attribute(xaml + "Key")!,
                element => (string?)element.Attribute("ResourceKey") ?? string.Empty
            );

        var requiredAccentColors = new Dictionary<string, string>
        {
            ["SystemAccentColor"] = "ProductColorPrimary",
            ["SystemAccentColorLight1"] = "ProductColorPrimaryHover",
            ["SystemAccentColorLight2"] = "ProductColorPrimaryLight2",
            ["SystemAccentColorLight3"] = "ProductColorPrimaryLight3",
            ["SystemAccentColorDark1"] = "ProductColorPrimaryPressed",
            ["SystemAccentColorDark2"] = "ProductColorPrimaryDark2",
            ["SystemAccentColorDark3"] = "ProductColorPrimaryDark3",
        };

        foreach (var (key, expectedToken) in requiredAccentColors)
        {
            Assert.True(
                staticResources.TryGetValue(key, out var actualToken),
                $"App.axaml 必须显式覆盖 Fluent 系统强调色资源 {key}。"
            );
            Assert.Equal(expectedToken, actualToken);
            Assert.Contains(expectedToken, tokens);
        }

        var requiredInteractionBrushes = new[]
        {
            "SystemControlHighlightAccentBrush",
            "SystemControlFocusVisualPrimaryBrush",
            "TextControlSelectionHighlightColor",
            "ScrollBarThumbFillPointerOver",
            "ScrollBarThumbFillPressed",
            "ScrollBarButtonArrowForegroundPointerOver",
            "ScrollBarButtonArrowForegroundPressed",
            "DataGridCellFocusVisualPrimaryBrush",
            "DataGridDropLocationIndicatorBackground",
            "DataGridColumnHeaderHoveredBackgroundBrush",
            "DataGridColumnHeaderPressedBackgroundBrush",
            "DataGridRowSelectedBackgroundBrush",
            "DataGridRowSelectedUnfocusedBackgroundBrush",
            "DataGridRowSelectedHoveredBackgroundBrush",
            "DataGridRowSelectedHoveredUnfocusedBackgroundBrush",
        };

        foreach (var key in requiredInteractionBrushes)
        {
            Assert.True(
                staticResources.TryGetValue(key, out var targetToken),
                $"App.axaml 必须覆盖 Fluent 交互强调色资源 {key}。"
            );
            Assert.StartsWith("ProductPrimary", targetToken, StringComparison.Ordinal);
            Assert.Contains(targetToken, tokens);
        }
    }

    [Fact]
    public void CommonLightControlThemesDoNotUseLegacyDarkOrSystemBlueTokens()
    {
        var legacyTokenRegex = new Regex(
            @"\b(?:PrimaryBackground|PrimaryForeground|PrimaryForegroundSubtle|PrimaryHoverBackground|DefaultGradient)\b"
        );
        var legacyBlueHexRegex = new Regex(
            @"#(?:409EFF|337ECC|ECF5FF|A0CFFF|0078D7|2F86FF)\b",
            RegexOptions.IgnoreCase
        );
        var checkedThemes = new HashSet<string>(StringComparer.Ordinal)
        {
            "Controls/Button.axaml",
            "Controls/ButtonSpinner.axaml",
            "Controls/CheckBox.axaml",
            "Controls/ComboBox.axaml",
            "Controls/ComboBoxItem.axaml",
            "Controls/FluentButtonSpinnerRepeatButton.axaml",
            "Controls/IconButton.axaml",
            "Controls/ImpedanceActionButtonTheme.axaml",
            "Controls/ListBox.axaml",
            "Controls/ListBoxItem.axaml",
            "Controls/NumericUpDown.axaml",
            "Controls/TabItem.axaml",
            "Controls/TextBox.axaml",
            "Controls/ToggleButton.axaml",
        };

        var violations = new List<string>();
        foreach (var (path, document) in LoadMarkup())
        {
            if (!checkedThemes.Contains(path))
                continue;

            foreach (var element in document.Descendants())
            {
                if (
                    element
                        .AncestorsAndSelf()
                        .Any(node => node.Name.LocalName == "Design.PreviewWith")
                )
                    continue;

                foreach (var attribute in element.Attributes())
                {
                    if (
                        legacyTokenRegex.IsMatch(attribute.Value)
                        || legacyBlueHexRegex.IsMatch(attribute.Value)
                    )
                        violations.Add($"{Location(path, attribute)} {attribute.Value}");
                }
            }
        }

        Assert.True(
            violations.Count == 0,
            "浅色共用控件主题禁止使用旧深色令牌或系统/ElementPlus 蓝："
                + Environment.NewLine
                + string.Join(Environment.NewLine, violations)
        );
    }

    [Fact]
    public void TextBoxThemeKeepsPrimaryFocusBorderVisible()
    {
        var textBoxDoc = LoadMarkup().Single(item => item.Path == "Controls/TextBox.axaml").Document;
        var focusBorderStyles = textBoxDoc
            .Descendants()
            .Where(e =>
                e.Name.LocalName == "Style"
                && (string?)e.Attribute("Selector") == "^:focus /template/ Border#PART_BorderElement"
            )
            .ToList();

        Assert.NotEmpty(focusBorderStyles);
        var lastFocusStyle = focusBorderStyles[^1];
        var borderBrush = lastFocusStyle
            .Elements()
            .FirstOrDefault(e =>
                e.Name.LocalName == "Setter" && (string?)e.Attribute("Property") == "BorderBrush"
            )
            ?.Attribute("Value")
            ?.Value;

        Assert.Equal("{DynamicResource ProductPrimary}", borderBrush);
    }

    [Fact]
    public void ControlThemesDoNotContainNestedTemplateSelectors()
    {
        var violations = new List<string>();
        foreach (var (path, document) in LoadMarkup())
        {
            foreach (var theme in document.Descendants().Where(e => e.Name.LocalName == "ControlTheme"))
            {
                foreach (var style in theme.Descendants().Where(e => e.Name.LocalName == "Style"))
                {
                    if (
                        style
                            .Ancestors()
                            .TakeWhile(a => a != theme)
                            .Any(a => a.Name.LocalName == "ControlTemplate")
                    )
                        continue;

                    var selector = (string?)style.Attribute("Selector") ?? string.Empty;
                    foreach (var branch in selector.Split(','))
                    {
                        var count = Regex.Matches(branch, @"/template/").Count;
                        if (count > 1)
                            violations.Add($"{Location(path, style)} {branch.Trim()}");
                    }
                }
            }
        }

        Assert.True(
            violations.Count == 0,
            "ControlTheme 内的 Style 选择器不能包含多个 /template/（请改写到子控件的局部 Styles 中）："
                + Environment.NewLine
                + string.Join(Environment.NewLine, violations)
        );
    }

    private static string PropertyName(string property)
    {
        var name = property.Trim('(', ')');
        return name[(name.LastIndexOf('.') + 1)..];
    }

    private static bool IsColorProperty(string property)
    {
        var name = PropertyName(property);
        return name.EndsWith("Color", StringComparison.Ordinal)
            || name.EndsWith("Brush", StringComparison.Ordinal)
            || name.EndsWith("Background", StringComparison.Ordinal)
            || name.EndsWith("Foreground", StringComparison.Ordinal)
            || name.EndsWith("Shadow", StringComparison.Ordinal)
            || name.EndsWith("Shadows", StringComparison.Ordinal)
            || name is "Fill" or "Stroke";
    }

    private static string Location(string path, XObject node) =>
        $"{path}:{((IXmlLineInfo)node).LineNumber}";

    private static IEnumerable<(string Path, XDocument Document)> LoadMarkup()
    {
        var source = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "EGGtCSPlatform")
        );
        foreach (var file in Directory.EnumerateFiles(source, "*.axaml", SearchOption.AllDirectories))
        {
            var path = Path.GetRelativePath(source, file).Replace('\\', '/');
            if (
                path.StartsWith("obj/", StringComparison.Ordinal)
                || path.StartsWith("bin/", StringComparison.Ordinal)
            )
                continue;
            yield return (path, XDocument.Load(file, LoadOptions.SetLineInfo));
        }
    }
}
