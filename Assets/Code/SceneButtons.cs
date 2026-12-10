using UnityEngine;
using UnityEngine.SceneManagement;

// Na Canvas v každé scéně. Tlačítka: On Click -> Canvas -> SceneButtons -> Load -> název scény.
public class SceneButtons : MonoBehaviour
{
    public void Load(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void Reload()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
