using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 100f;
    // Góc quay mỗi khung bằng tốc độ góc nhân thời gian.
    void Update() => transform.Rotate(0, 0, degreesPerSecond * Time.deltaTime);

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || !other.TryGetComponent<PlayerMovement>(out _)) return;
        gameObject.SetActive(false);
        FindFirstObjectByType<RoundController>().Collect();
    }
}
