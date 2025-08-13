using Heroicsolo.DI;

namespace Glitchborne.Pool
{
    public interface IPoolReturner<T>
    {
        void ReturnToPool(T objectToReturn);
    }
}

