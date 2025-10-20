using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class QuitButtonHandler : MonoBehaviour
{
    [SerializeField] private Button exitButton;

    private void Awake()
    {
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(QuitApp);
        }
        else
        {
            Debug.LogWarning("Quit button not assigned!");
        }
    }

    private void QuitApp()
    {
        Application.Quit(); 

    }
}
