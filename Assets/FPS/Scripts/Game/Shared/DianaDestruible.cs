using UnityEngine;
using Unity.FPS.Game;

namespace Unity.FPS.Game
{
    public class DianaDestruible : MonoBehaviour
    {
        private Health m_Health;

        void Start()
        {
            m_Health = GetComponent<Health>();
            if (m_Health != null)
            {
                // Se suscribe al evento de muerte del Health original
                m_Health.OnDie += Morir;
            }
        }

        void Morir()
        {
            // Los puntos se suman solos porque el Health del asset lo hace
            gameObject.SetActive(false);
            Debug.Log("¡Diana eliminada y puntos sumados!");
        }
    }
}