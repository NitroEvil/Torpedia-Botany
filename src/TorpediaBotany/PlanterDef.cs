using System.Xml.Serialization;
using Torpedia;
using Torpedia.Animation;
using Torpedia.ModSystem;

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
    /// The animation signal for how far the growth under way has come, from 0 to 1.
    /// </summary>
    [XmlElement("GrownSignalRef")]
    public DataRef<AnimSignalDef>? GrownSignalRef;

    /// <summary>
    /// The animation signal that is 1 while a growth advances and 0 while it is paused or there is none.
    /// </summary>
    [XmlElement("RunningSignalRef")]
    public DataRef<AnimSignalDef>? RunningSignalRef;

    /// <summary>
    /// The animation signal that is 1 while the crop is seaweed, which grows under water, and 0 otherwise.
    /// </summary>
    [XmlElement("FloodedSignalRef")]
    public DataRef<AnimSignalDef>? FloodedSignalRef;

    /// <summary>
    /// An orange tree needs the powered planter's two tiles, so a planter that draws no power grows no oranges.
    /// </summary>
    public bool Grows(string? product) => !(NoPowerDraw && product == "Oranges");

    public override Thing ToInstance() => new Planter(this);

    protected override void CollectPublishedSignals(List<AnimSignalDef> into)
    {
        if (GrownSignalRef?.Def is { } grown)
        {
            into.Add(grown);
        }
        if (RunningSignalRef?.Def is { } running)
        {
            into.Add(running);
        }
        if (FloodedSignalRef?.Def is { } flooded)
        {
            into.Add(flooded);
        }
    }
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
