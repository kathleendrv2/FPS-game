using UnityEngine;
using TMPro; // Si esto da error rojo, mira el paso 2 abajo

namespace Unity.FPS.Game
{
    public class ControladorPuntos : MonoBehaviour
    {
        public static ControladorPuntos instancia;
        public TextMeshProUGUI textoMarcador;
        private int puntajeTotal = 0;

        void Awake()
        {
            // Esto permite que otros scripts encuentren al controlador fácilmente
            instancia = this;
        }

        public void SumarPuntos(int cantidad)
        {
            puntajeTotal += cantidad;
            if (textoMarcador != null)
            {
                textoMarcador.text = "Puntos: " + puntajeTotal;
            }
        }
    }
}