using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RoundController : MonoBehaviour
{
    public Text score;
    public GameObject victory;
    private int total, collected;
    void Start()
    {
        total = FindObjectsByType<Rotator>(FindObjectsSortMode.None).Length;
        Refresh();
        Debug.Log("[CubeRunner] Level1 started");
    }
    public void Collect()
    {
        collected++;
        Refresh();
        if (collected == total) victory.SetActive(true);
    }
    void Refresh() => score.text = $"XU   {collected} / {total}";
}
