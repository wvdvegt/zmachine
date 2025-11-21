namespace ZMachine.V3.Objects
{
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Explicit)]
    public struct ZHeader
    {
        [FieldOffset(0x00)]
        public byte version;

        [FieldOffset(0x06)]
        public ushort mainRoutineEntryPointAddress;

        [FieldOffset(0x08)]
        public ushort dictionaryAddress;

        [FieldOffset(0x0a)]
        public ushort objectTableAddress;

        [FieldOffset(0x0c)]
        public ushort globalVariablesTableAddress;

        [FieldOffset(0x18)]
        public ushort abbreviationsTableAddress;

    }

}
