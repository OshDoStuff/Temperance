using UnityEngine;

public class GlobalFlags : MonoBehaviour
{
    public static GlobalFlags Instance;

    public bool isSlow;
    public float TimeSlowScale = 0.01f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}