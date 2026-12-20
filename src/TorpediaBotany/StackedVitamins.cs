using System.Xml.Serialization;
using Torpedia;

namespace TorpediaBotany;

/// <summary>
/// The XML tag &lt;StackedVitamins&gt;: the game's vitamins as a stackable item, one dose per bottle.
/// </summary>
public sealed class StackedVitaminsDef : StackableDef
{
    [XmlElement("VitaminCFraction")]
    public FloatReference VitaminCFraction = null!;

    public override Thing ToInstance() => new StackedVitamins(this);

    public override void Normalize()
    {
        base.Normalize();
        SpecCheck check = new("StackedVitamins", Id, "VitaminCFraction");
        check.Present(VitaminCFraction);
        check.Fraction(check.Positive(VitaminCFraction, "VitaminCFraction"), "VitaminCFraction");
        check.Positive(TimeToUse, "TimeToUse");
    }
}

/// <summary>
/// The game's <see cref="Vitamins"/> as a <see cref="Stackable"/>, after <see cref="Bandage"/>: a dose takes one
/// bottle from the stack. A saved single bottle loads as a stack of 1, the default quantity.
/// </summary>
public sealed class StackedVitamins(StackedVitaminsDef def) : Stackable(def), ITimedUseable
{
    public float ProcessTime => TimeToUse;

    public float CurrentProgress { get; set; }

    public override InteractionResult OnInteraction(InteractionObject interaction, bool doInteraction = false)
    {
        if (interaction.Interaction != Interaction.TakeVitamins)
        {
            return base.OnInteraction(interaction, doInteraction);
        }
        Human selectedHuman = CursorManager.Instance.SelectedHuman;
        if (!selectedHuman)
        {
            return InteractionResult.Disabled(DisabledReasonKind.NoCrewSelected);
        }
        if (!selectedHuman.LacksVitaminC)
        {
            return InteractionResult.Disabled(DisabledReasonKind.VitaminCFull, selectedHuman);
        }
        if (doInteraction)
        {
            selectedHuman.UseForVitaminC(this);
        }
        return InteractionResult.Enabled;
    }

    public bool ProcessItem(Human human)
    {
        if (!this)
        {
            return true;
        }
        if (human.CarriedItem != this)
        {
            human.TryCarryItem(this);
        }
        CurrentProgress += GameTime.DeltaTime;
        if (CurrentProgress < ProcessTime)
        {
            return false;
        }
        human.VitaminC += human.MaxVitaminC * def.VitaminCFraction;
        CurrentProgress = 0f;
        Quantity--;
        return true;
    }

    public float GetTimeRatio() => ProcessTime != 0f ? CurrentProgress / ProcessTime : 0f;
}
