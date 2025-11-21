namespace ZMachine.V3
{
    using System;
    using System.Reflection.PortableExecutable;

    public partial class ZProcessor : ZBase
    {
        public delegate void RestartDelegate();
        public delegate void SaveDelegate();
        public delegate void RestoreDelegate();
        public delegate void VerifyDelegate();

        public event RestartDelegate RestartEvent;
        public event SaveDelegate SaveEvent;
        public event RestoreDelegate RestoreEvent;
        public event VerifyDelegate VerifyEvent;

        public ushort push(ushort value)
        {
            this.CurrentFrame.Stack.Push(value);

            return 0;
        }

        public ushort pull(ref ushort variable)
        {
            variable = this.CurrentFrame.Stack.Pop();

            return 0;
        }

        public ushort quit()
        {
            this.CurrentFrame = null;
            this.CallStack.Clear();

            return 0;
        }

        public ushort restart()
        {
            RestartEvent?.Invoke();

            return 0;
        }

        public ushort restore()
        {
            RestoreEvent?.Invoke();

            return 0;
        }

        public ushort save()
        {
            string state = _zmachine.GetState();
            
            SaveEvent?.Invoke();

            return 0;
        }

        public ushort verify()
        {
            VerifyEvent?.Invoke();

            return 0;
        }
    }
}
