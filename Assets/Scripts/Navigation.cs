using UnityEngine;
using UnityEngine.SceneManagement;

public class Navigation : MonoBehaviour
{
    public void Play() => SceneManager.LoadScene("Level1");
    public void Menu() => SceneManager.LoadScene("Menu");
}
