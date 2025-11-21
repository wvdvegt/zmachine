namespace ZMachine.V3.Objects
{
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential, Pack = 1)] // Pack is required because struct is an odd number of bytes
    public struct ZObjectEntry
    {
        public byte attributes1;
        public byte attributes2;
        public byte attributes3;
        public byte attributes4;

        public byte parent;

        public byte sibling;

        public byte child;

        public ushort propertyTableAddress;
    }

}
