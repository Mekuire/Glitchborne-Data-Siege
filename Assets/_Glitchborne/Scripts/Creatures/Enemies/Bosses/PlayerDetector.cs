using System;
using UnityEngine;
using UnityEngine.Events;

namespace Glitchborne
{
    [RequireComponent(typeof(Collider2D))]
    public class PlayerDetector : MonoBehaviour
    {
        public UnityEvent<Player> OnDetected;

        private Collider2D _detectTrigger;

        public void Awake()
        {
            _detectTrigger = GetComponent<Collider2D>();
            _detectTrigger.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            Player player = collision.GetComponentInParent<Player>();
            
            if (player)
            {
                Debug.Log("Detected");
                
                OnDetected?.Invoke(player);
            }
        }

        public void Disable()
        {
            _detectTrigger.enabled = false;
        }

        public void Enable(float delay = 0.2f)
        {
            Invoke(nameof(EnableInternal), delay);
        }

        private void EnableInternal()
        {
            _detectTrigger.enabled = true;
        }
    }
}