using System;
using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _time;

    public void BeginTimer(float _startTime)
    {
        _time = _startTime;
    }

    private void Update()
    {
        _time -= Time.deltaTime;
        if (TimeOver())
        {
            Destroy(gameObject);
        }
    }

    public float GetTimeLeft()
    {
        return _time;
    }

    public bool TimeOver()
    {
        return _time <= 0;
    }
}
