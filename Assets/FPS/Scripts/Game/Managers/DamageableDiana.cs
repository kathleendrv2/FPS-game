using UnityEngine;
using Unity.FPS.Game;

namespace Unity.FPS.Game
{
    public class DamageableDiana : MonoBehaviour
    {
        [Tooltip("Multiplicador de daño")]
        public float DamageMultiplier = 1f;

        [Header("Conexión Manual")]
        [Tooltip("Arrastra aquí el objeto padre que tiene el script Health")]
        public Health Health;

        public void InflictDamage(float damage, bool isExplosionDamage, GameObject damageSource)
        {
            if (Health != null)
            {
                var totalDamage = damage;

                if (!isExplosionDamage)
                {
                    totalDamage *= DamageMultiplier;
                }

                // Aplicar el daño al script Health que arrastraste
                Health.TakeDamage(totalDamage, damageSource);
                Debug.Log("¡Impacto en Diana! Daño enviado al Health del padre.");
            }
            else
            {
                Debug.LogWarning("¡Error! No has arrastrado el Health al Damageable de la diana.");
            }
        }
    }
}