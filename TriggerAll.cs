using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class TriggerAll : MonoBehaviour
{
    public UnityEvent TriggerActiveEvent;
    public void OnTriggerEnter(Collider player)
    {
        if (player.tag == "Player")
        {
        TriggerActiveEvent.Invoke();
        }
    }
}

