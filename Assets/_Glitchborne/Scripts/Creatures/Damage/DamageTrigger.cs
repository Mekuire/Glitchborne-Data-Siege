using System.Collections.Generic;
using UnityEngine;

namespace Glitchborne
{
    [RequireComponent (typeof(Collider2D))]
    public class DamageTrigger : MonoBehaviour
    {
        [SerializeField] private LayerMask _damageLayer;
        private Collider2D _damageTrigger;

        public void Initialize()
        {
            _damageTrigger = GetComponent<Collider2D>();
            _damageTrigger.isTrigger = true;
        }

        private Collider2D[] _overlapResults = new Collider2D[20];

        public List<GameObject> GetEnemiesInTrigger()
        {
            ContactFilter2D filter = new()
            {
                useLayerMask = true,
                layerMask = _damageLayer,
                useTriggers = true
            };

            int count = _damageTrigger.Overlap(filter, _overlapResults);

            List<GameObject> enemies = new();
            for (int i = 0; i < count; i++)
            {
                enemies.Add(_overlapResults[i].gameObject);
            }

            return enemies;
        }
    }
}
