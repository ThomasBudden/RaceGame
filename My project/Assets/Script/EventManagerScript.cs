using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class EventManagerScript : MonoBehaviour
{
    public static EventManagerScript current;

    private void Awake()
    {
        current = this;
    }

    public event Action FinishLap;
    public void onFinishLap()
    {
        if (FinishLap != null)
        {
            FinishLap();
        }
    }
}
