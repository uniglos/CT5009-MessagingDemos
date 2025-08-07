using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class EnterToExecuteButton : MonoBehaviour
{
    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Return))
        {
            button.onClick.Invoke();
        }
    }
}


