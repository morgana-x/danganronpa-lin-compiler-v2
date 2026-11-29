namespace LinLib.LIN.Opcodes;

public class SwitchGameStateOpcode(string name, int[] argsizes) : Opcode(name, argsizes)
{
    public override string DecompileArg(Game game, int[] args, int argIndex, int argValue)
    {
        if (argIndex == 0)
        {
            var name = Enum.GetName(typeof(Enums.Dr2SwitchState), argValue);
            if (name != null) return name;
        }

        return base.DecompileArg(game, args, argIndex, argValue);
    }
}