using ExControls;
using GVDEditor.UI.Controls;
using ToolsCore;
using ToolsCore.Iniss.StateDgm;
using ToolsCore.Tools;
using ToolsCore.XML;

namespace GVDEditor.Tests.UI.Controls;

/// <summary>
/// Pole stavoveho diagramu s prepinacom [ƒ]: zvyraznenie tlacidla v rezime vyrazu prezije temu (zobrazenie ineho
/// editora, zmena schemy za behu).
/// </summary>
[TestClass]
public class SdDynamicFieldTests
{
    private static readonly Styles<Style> Schemes = Styles<Style>.CreateDefault();

    [TestMethod]
    [DataRow(StyleNames.Light, StyleNames.Dark)]
    [DataRow(StyleNames.Dark, StyleNames.Light)]
    public void Vyraz_PoZmeneSchemy_TlacidloOstaneZvyraznene(string first, string second)
    {
        var previous = GlobSettings.UsingStyle;
        try
        {
            GlobSettings.UsingStyle = Schemes[first];
            using var font = new Font("Consolas", 9);
            using var field = SdDynamicField.Number(new SdEditorContext(null, [], font), 0, 100, 1, false);
            FormUtils.ChangeStyleOfControls(Schemes[first], new Control[] { field });
            field.Value = StateDgmDynamic.FromExpression("1 + 1");

            var style = Schemes[second];
            GlobSettings.UsingStyle = style;
            FormUtils.ChangeStyleOfControls(style, new Control[] { field });
            var fx = Descendants(field).OfType<ExButton>().Single();

            Assert.AreEqual(style.ControlsColorScheme.Highlight.BackColor.ToArgb(), fx.BackColor.ToArgb(), "rezim vyrazu");
            Assert.AreEqual(style.ControlsColorScheme.Highlight.ForeColor.ToArgb(), fx.ForeColor.ToArgb());

            field.Value = StateDgmDynamic.FromNumber(5);

            Assert.AreEqual(style.ControlsColorScheme.Button.BackColor.ToArgb(), fx.BackColor.ToArgb(), "cislo");
            Assert.AreEqual(style.ControlsColorScheme.Button.ForeColor.ToArgb(), fx.ForeColor.ToArgb());
        }
        finally
        {
            GlobSettings.UsingStyle = previous;
        }
    }

    private static IEnumerable<Control> Descendants(Control control) =>
        control.Controls.Cast<Control>().SelectMany(child => Descendants(child).Prepend(child));
}
