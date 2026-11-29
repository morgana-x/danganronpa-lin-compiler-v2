namespace LinLib.LIN.Opcodes;

public class CheckIslandModeStatOpcode(string name) : Opcode(name, [1, 1, 1, 2], true, true)
{
    public override string DecompileArg(Game game, int[] args, int argIndex, int argValue)
    {
        Type? type = getSegementIndex(argIndex) switch
        {
            2 => typeof(Enums.Dr2FlagCompare),
            4 => typeof(Enums.DrFlagJoiner),
            _ => null
        };

        if (type != null)
        {
            var name = Enum.GetName(type, argValue);
            if (name != null) return name;
        }

        return base.DecompileArg(game, args, argIndex, argValue);
    }
}