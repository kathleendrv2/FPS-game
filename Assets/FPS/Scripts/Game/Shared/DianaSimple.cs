using UnityEngine;

namespace Unity.FPS.Game
{
    public class DianaSimple : MonoBehaviour
    {
        // Solo necesitamos saber si ya murió para no repetir puntos
        private bool destruida = false;

        // Detecta cuando algo entra en su espacio (como la bala)
        private void OnTriggerEnter(Collider other)
        {
            if (destruida) return;

            // Si el nombre de lo que choca contiene "Projectile" (que es como se llaman las balas)
            if (other.name.Contains("Projectile") || other.CompareTag("Projectile"))
            {
                Morir();
            }
        }

        // Detecta choque físico real (por si la bala no es trigger)
        private void OnCollisionEnter(Collision collision)
        {
            if (destruida) return;

            if (collision.gameObject.name.Contains("Projectile") || collision.gameObject.CompareTag("Projectile"))
            {
                Morir();
            }
        }

        void Morir()
        {
            destruida = true;
            Debug.Log("¡DIANA DESTRUIDA POR IMPACTO DIRECTO!");

            // Sumar puntos al controlador
            if (ControladorPuntos.instancia != null)
            {
                ControladorPuntos.instancia.SumarPuntos(10);
            }

            // APAGAR EL OBJETO
            gameObject.SetActive(false);
        }
    }
}