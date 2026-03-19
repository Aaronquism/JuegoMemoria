using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleSceneChanger : MonoBehaviour
{
    public void GoToGame1Scene()
    {
        SceneManager.LoadScene("Facil");
    }

    public void GoToMenuScene()
    {
        SceneManager.LoadScene("Titulo");
    }

    public void GoToMedioScene()
    {
        SceneManager.LoadScene("Medio");
    }

    public void GoToDificilScene()
    {
        SceneManager.LoadScene("Dificil");
    }

    public void GoToOpcionesScene()
    {
        SceneManager.LoadScene("Opciones");
    }

    public void GoToEndScene()
    {
        SceneManager.LoadScene("FinDeJuego");
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    
    public void QuitGame()
    {
#if UNITY_EDITOR
        
        UnityEditor.EditorApplication.isPlaying = false;
#else
            // Esto SOLO se ejecuta en builds (juego compilado)
            Application.Quit();
#endif

     
        Debug.Log("Saliendo del juego...");
    }

}