using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class netReceiver : MonoBehaviour
{
    [SerializeField]
    TextMeshPro textMesh;
    int score = 0;

    void OnTriggerEnter(Collider other)
    {
        textMesh.text = "Score: " + ++score;
    }
}
