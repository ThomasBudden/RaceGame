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
    public event Action Check1;
    public void onCheck1()
    {
        if (Check1 != null)
        {
            Check1();
        }
    }
    public event Action Check2;
    public void onCheck2()
    {
        if (Check2 != null)
        {
            Check2();
        }
    }
}
