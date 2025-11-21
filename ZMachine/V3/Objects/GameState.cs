namespace ZMachine.V3.Objects
{
    using System.Collections.Generic;

    public class GameState
    {
        public byte[] CompressedMemory { get; set; }

        public Stack<CallStackFrame> CallStack { get; set; }
    }
}
