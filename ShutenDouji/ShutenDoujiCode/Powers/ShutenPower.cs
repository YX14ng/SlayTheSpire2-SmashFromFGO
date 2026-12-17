using BaseLib.Extensions;
using ShutenDouji.ShutenDoujiCode.Extensions;

namespace ShutenDouji.ShutenDoujiCode.Powers;

public abstract class ShutenPower : FGOCorePower
{
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();

    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}
