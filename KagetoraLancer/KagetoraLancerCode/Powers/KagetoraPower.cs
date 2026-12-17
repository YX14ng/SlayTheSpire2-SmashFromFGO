using BaseLib.Extensions;
using KagetoraLancer.KagetoraLancerCode.Extensions;

namespace KagetoraLancer.KagetoraLancerCode.Powers;

public abstract class KagetoraPower : FGOCorePower
{
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();

    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}
