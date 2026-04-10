using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public UnityEvent eventet;

    public void runEvent()
    {
       eventet.Invoke();
    }


}
