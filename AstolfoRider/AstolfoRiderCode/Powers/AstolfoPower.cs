using AstolfoRider.AstolfoRiderCode.Extensions;
using BaseLib.Extensions;

namespace AstolfoRider.AstolfoRiderCode.Powers;

public abstract class AstolfoPower : FGOCorePower
{
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}
