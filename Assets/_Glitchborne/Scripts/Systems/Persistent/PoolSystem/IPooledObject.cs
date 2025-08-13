using UnityEngine;

namespace Glitchborne.Pool
{
    public interface IPooledObject
    {
        string GetName();
        void SetName(string name);
        GameObject GetGameObject();
    }
}
