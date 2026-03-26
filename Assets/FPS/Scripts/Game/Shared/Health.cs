using UnityEngine;
using UnityEngine.Events;

namespace Unity.FPS.Game
{
    public class Health : MonoBehaviour
    {
        [Tooltip("Maximum amount of health")] public float MaxHealth = 10f;

        [Tooltip("Health ratio at which the critical health vignette starts appearing")]
        public float CriticalHealthRatio = 0.3f;

        // --- VARIABLES PARA LOS PUNTOS ---
        [Tooltip("Puntos que otorga este objeto al morir")]
        public int puntosAlMorir = 10;
        [Tooltip("Marcar solo si este objeto es el Jugador")]
        public bool esElJugador = false;

        // Cambiamos la propiedad por una variable para que no haya errores
        [Tooltip("Si está marcado, el objeto no recibirá daño")]
        public bool Invincible = false;

        public UnityAction<float, GameObject> OnDamaged;
        public UnityAction<float> OnHealed;
        public UnityAction OnDie;

        public float CurrentHealth { get; set; }
        // Borramos la línea vieja de Invincible { get; set; }

        public bool CanPickup() => CurrentHealth < MaxHealth;
        public float GetRatio() => CurrentHealth / MaxHealth;
        public bool IsCritical() => GetRatio() <= CriticalHealthRatio;

        bool m_IsDead;

        void Start()
        {
            CurrentHealth = MaxHealth;

            // Forzamos que los enemigos NO sean invencibles al empezar
            if (!esElJugador)
            {
                Invincible = false;
            }
        }

        public void Heal(float healAmount)
        {
            float healthBefore = CurrentHealth;
            CurrentHealth += healAmount;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth);

            float trueHealAmount = CurrentHealth - healthBefore;
            if (trueHealAmount > 0f)
            {
                OnHealed?.Invoke(trueHealAmount);
            }
        }

        public void TakeDamage(float damage, GameObject damageSource)
        {
            // Si Invincible es true, el código se sale aquí y no resta vida
            if (Invincible)
                return;

            float healthBefore = CurrentHealth;
            CurrentHealth -= damage;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth);

            float trueDamageAmount = healthBefore - CurrentHealth;
            if (trueDamageAmount > 0f)
            {
                OnDamaged?.Invoke(trueDamageAmount, damageSource);
            }

            HandleDeath();
        }

        public void Kill()
        {
            CurrentHealth = 0f;
            OnDamaged?.Invoke(MaxHealth, null);
            HandleDeath();
        }

        void HandleDeath()
        {
            if (m_IsDead) return;

            if (CurrentHealth <= 0f)
            {
                m_IsDead = true;

                if (!esElJugador)
                {
                    if (ControladorPuntos.instancia != null)
                    {
                        ControladorPuntos.instancia.SumarPuntos(puntosAlMorir);
                    }
                    Debug.Log("¡Objetivo destruido! Puntos ganados: " + puntosAlMorir);
                }

                OnDie?.Invoke();
            }
        }
    }
}