namespace OberonPretender.OberonPretenderCode.Cards;

/// <summary>Una carta de comando Quick de Oberon.</summary>
public interface IQuickCard : ICommandTyped
{
    CommandType ICommandTyped.CommandType => CommandType.Quick;
    bool ICommandTyped.IsNoblePhantasm => false;
}
