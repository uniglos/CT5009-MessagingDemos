using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Diagnostics;

public class SpeedTestMessages : MonoBehaviour
{
    public const int count = 100000;
    public delegate void MessageDelegate(string message);
    public event MessageDelegate MessageEvent;

    [System.Serializable]
    public class UnityMessageEvent : UnityEvent<string> { }

    [SerializeField]
    private UnityMessageEvent unityEvent = new UnityMessageEvent();

    public void DisplayMessage(string Message)
    {
        GetComponent<Text>().text = Message;
    }

    public void ButtonClicked()
    {
        var sendMessageTimer = new Stopwatch();
        var methodCallTimer = new Stopwatch();
        var unityEventDispatchTimer = new Stopwatch();
        var eventDispachTimer = new Stopwatch();

        // Send Message
        sendMessageTimer.Start();
        for (int i = 0; i < count; i++)
        {
            gameObject.SendMessage("DisplayMessage", "Clicked!");
        }
        sendMessageTimer.Stop();

        // Unity Events
        unityEvent.AddListener(DisplayMessage);

        unityEventDispatchTimer.Start();
        for (int i = 0; i < count; i++)
        {
            unityEvent.Invoke("Clicked!");
        }
        unityEventDispatchTimer.Stop();

        unityEvent.RemoveListener(DisplayMessage);

        // Events
        MessageEvent += DisplayMessage;

        eventDispachTimer.Start();
        for (int i = 0; i < count; i++)
        {
            MessageEvent("Clicked!");
        }
        eventDispachTimer.Stop();

        // Method
        methodCallTimer.Start();
        for (int i = 0; i < count; i++)
        {
            DisplayMessage("Clicked!");
        }
        methodCallTimer.Stop();

        MessageEvent -= DisplayMessage;

        DisplayMessage(CreateMessage("Send message", sendMessageTimer) +
            CreateMessage("Unity Events", unityEventDispatchTimer) +
            CreateMessage("C# Events", eventDispachTimer) +
            CreateMessage("Method Call", methodCallTimer));
    }

    private string CreateMessage(string type, Stopwatch stopwatch)
    {
        return type + " took: " + stopwatch.Elapsed.TotalMilliseconds / count + "ms on average over " + string.Format("{0:n0}", count) + " runs.\n";
    }
}
