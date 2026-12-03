using UnityEngine;
using UnityEngine.SceneManagement;

// Funciones de los botones del Menu principal y de la pantalla de Game Over.
public class MenuManager : MonoBehaviour
{
    public void Jugar()
    {
        GameManager.ResetGame();   // Nueva partida: 3 vidas y velocidad normal
        SceneManager.LoadScene("Level1");
    }

    public void IrAlMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit();
    }
}
