

namespace GGPOCS
{
    public struct GameInput
    {
        public enum Constants
        {
            NullFrame = -1
        }

        //Members
        int frame;
        int size;
        char bits = new char [Define.GAMEINPUT_MAX_PLAYERS * Define.GAMEINPUT_MAX_BYTES];
    

        //Methods
        public bool IsNull() => frame == Constants.NullFrame;
        public void Init(int frame, int size, char[] bits)
        {
            this.frame = frame;
            this.size = size;
            this.bits = bits;
        }


        public bool Value(int i)
        {
            return bits[i/8] & (1 << (i % 8)) != 0;
        }

        public void Set(int i)
        {
            bits[i/8] |= (char)(1 << (i % 8));
        }
        
        public void Clear(int i)
        {
            bits[i/8] &= (char)~(1 << (i % 8));
        }

        public void Erase()
        {
            bits.Clear();
        }

        public void Desc(char[] buf, int buf_size, bool show_frame = true)
        {
            // Implementation for description
            assert(size);
            int remaining = buf_size;
            if(show_frame)
            {
                int written = snprintf(buf, remaining, "frame %d: ", frame);
                buf += written;
                remaining -= written;
            }

        }

        public void Log(string prefix, bool show_frame = true)
        {
            // Implementation for logging
        }

        public bool Equal(GameInput input, bool bitsonly = false)
        {
            if (!bitsonly && frame != input.frame)
                return false;
            if (size != input.size)
                return false;
            for (int i = 0; i < size; i++)
            {
                if (Value(i) != input.Value(i))
                    return false;
            }
            return true;
        }
    }

}