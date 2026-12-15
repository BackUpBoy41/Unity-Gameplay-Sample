using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameEvent")]
public class GameEvent : ScriptableObject
{
    public List<GameEventListener> listeners = new List<GameEventListener>();

    public void Raise()
    {
        for (int i = 0; i < listeners.Count; i++)
        {
            listeners[i].OnEventRaised();
            Debug.Log("Event Raised");
        }
    }
    public void RaiseWithInt(int myInt)
    {
        for (int i = 0; i < listeners.Count; i++)
        {
            listeners[i].OnEventRaisedWithInt(myInt);
        }
    }
    public void RaiseWithrb(Rigidbody2D rb)
    {
        for (int i = 0; i < listeners.Count; i++)
        {
            listeners[i].OnEventRaisedWithRb(rb);
        }
    }
    public void RaiseWithGameObject(GameObject gameObject)
    {
        for (int i = 0; i < listeners.Count; i++)
        {
            listeners[i].OnEventRaisedWithGameObject(gameObject);
        }
    }
    public void RaiseWithPlayerScript(PlayerScript player)
    {

        for (int i = 0; i < listeners.Count; i++)
        {
            listeners[i].OnEventRaisedWithPlayerScript(player);
        }
    }
    public void RaiseWithVector3(Vector3 position)
    {
        for (int i = 0; i < listeners.Count; i++)
        {
            listeners[i].OnEventRaisedWithVector3(position);
        }
    }
    public void RaiseWithString(string value)
    {
        for (int i = 0; i < listeners.Count; i++)
        {
            listeners[i].OnEventRaisedWithString(value);
        }
    }


    public void RegisterListeners(GameEventListener listener)
    {
        if (!listeners.Contains(listener))
        {
            listeners.Add(listener);
        }
    }
    public void UnregisterListeners(GameEventListener listener)
    {
        if (listeners.Contains(listener))
        {
            listeners.Remove(listener);
        }
    }


}
