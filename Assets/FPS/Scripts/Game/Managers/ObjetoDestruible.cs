using UnityEngine;
using Unity.FPS.Game;
using UnityEngine.SceneManagement; // Importante para cambiar de escena

namespace Unity.FPS.Game
{
    public class ObjetoDestruible : MonoBehaviour
    {
        private Health m_Health;

        [Tooltip("Escribe el nombre exacto de tu escena de Menú o Victoria")]
        public string NombreEscenaFinal = "WinScene";

        void Start()
        {
            m_Health = GetComponent<Health>();
            if (m_Health != null)
            {
                m_Health.OnDie += Morir;
            }
        }

        void Morir()
        {
            Debug.Log(gameObject.name + " destruido.");

            // Buscamos cuántas pirámides quedan con este script en la escena
            ObjetoDestruible[] restantes = Object.FindObjectsByType<ObjetoDestruible>(FindObjectsSortMode.None);

            // Si queda 1 (la que se está destruyendo ahora), cambiamos de escena
            if (restantes.Length <= 1)
            {
                Debug.Log("¡Última pirámide! Cargando menú...");
                // Cargamos la escena directamente por su nombre
                SceneManager.LoadScene(NombreEscenaFinal);
            }

            // Destruimos el objeto físico antes de irnos
            Destroy(gameObject, 0.1f);
        }
    }
}