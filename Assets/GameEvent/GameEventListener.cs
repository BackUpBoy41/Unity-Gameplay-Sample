using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


[System.Serializable]
public class GameEventWithInt : UnityEvent<int> { }

[System.Serializable]
public class GameEventWithRb : UnityEvent<Rigidbody2D> { }
[System.Serializable]
public class GameEventWithGameObject : UnityEvent<GameObject> { }
[System.Serializable]
public class GameEventWithPlayerScript : UnityEvent<PlayerScript> { }
[System.Serializable]
public class GameEventWithVector3 : UnityEvent<Vector3> { }
[System.Serializable]
public class GameEventWithString : UnityEvent<string> { }


public class GameEventListener : MonoBehaviour
{
    public GameEvent gameEvent;
    public UnityEvent response;
    public GameEventWithInt responseWithInt;
    public GameEventWithRb responseWithRb;
    public GameEventWithGameObject responseWithGameObject;
    public GameEventWithPlayerScript responseWithPlayerScript;
    public GameEventWithVector3 responseWithVector3;
    public GameEventWithString responseWithString;

    private void OnEnable()
    {
        gameEvent.RegisterListeners(this);
    }

    private void OnDisable()
    {
        gameEvent.UnregisterListeners(this);
    }

    public void OnEventRaised()
    {
        response?.Invoke();
    }

    public void OnEventRaisedWithInt(int i)
    {
        responseWithInt?.Invoke(i);
    }

    public void OnEventRaisedWithRb(Rigidbody2D rb)
    {
        responseWithRb?.Invoke(rb);
    }
    public void OnEventRaisedWithGameObject(GameObject go)
    {
        responseWithGameObject?.Invoke(go);
    }
    public void OnEventRaisedWithPlayerScript(PlayerScript playerScript)
    {
        responseWithPlayerScript?.Invoke(playerScript);
    }
    public void OnEventRaisedWithVector3(Vector3 position)
    {
        responseWithVector3?.Invoke(position);
    }

    public void OnEventRaisedWithString(string value)
    {
        responseWithString?.Invoke(value);
    }
}
