using System.Xml.Serialization;
using Torpedia;

namespace TorpediaBotany;

/// <summary>
/// The XML tag &lt;Planter&gt;: a crafting bench whose recipes grow without an operator.
/// </summary>
public sealed class PlanterDef : ManufacturingDeviceDef
{
    /// <summary>
    /// Grows only by day, above water and open to the sky, instead of only while powered.
    /// </summary>
    [XmlAttribute("NeedsDaylight")]
    public bool NeedsDaylight;

    /// <summary>
    /// A light the planter casts while on and powered.
    /// </summary>
    [XmlElement("GrowLight")]
    public GrowLight? GrowLight;

    /// <summary>
    /// An orange tree needs the powered planter's two tiles, so a planter that draws no power grows no oranges.
    /// </summary>
    public bool Grows(string? product) => !(NoPowerDraw && product == "Oranges");

    public override Thing ToInstance() => new Planter(this);
}

public sealed class GrowLight
{
    [XmlAttribute("Range")]
    public float Range;

    [XmlAttribute("Power")]
    public float Power;

    [XmlAttribute("Falloff")]
    public float Falloff = 1f;

    [XmlAttribute("R")]
    public float R = 1f;

    [XmlAttribute("G")]
    public float G = 1f;

    [XmlAttribute("B")]
    public float B = 1f;
}
