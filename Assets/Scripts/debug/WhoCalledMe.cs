using UnityEngine;

public class WhoCalledMe : MonoBehaviour
{
    void OnEnable()
    {
        Debug.Log($"[ENABLED] {gameObject.name} (frame {Time.frameCount})\n{System.Environment.StackTrace}", gameObject);
    }

    void OnDisable()
    {
        Debug.Log($"[DISABLED] {gameObject.name} (frame {Time.frameCount})\n{System.Environment.StackTrace}", gameObject);
    }
}