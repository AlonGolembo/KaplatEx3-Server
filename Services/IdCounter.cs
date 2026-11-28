using System.Threading;

namespace KaplatEx3_Server.Services
{
    public class IdCounter
    {
        private int _maxId;

        public void Initialize(int startValue)
        {
            _maxId = startValue;
        }

        public int Next()
        {
            return Interlocked.Increment(ref _maxId);
        }
    }
}
