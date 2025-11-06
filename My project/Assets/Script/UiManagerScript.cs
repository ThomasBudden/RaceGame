using UnityEngine;
using TMPro;

public class UiManagerScript : MonoBehaviour
{
    public TMP_Text timeTxt;
    public TMP_Text highTxt;
    public float StartTime;
    public float bestTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartTime = Time.time;
        EventManagerScript.current.FinishLap += OnFinishLap;
    }

    // Update is called once per frame
    void Update()
    {
        timeTxt.text = (Time.time - StartTime).ToString();
    }
    private void OnFinishLap()
    {
        if (Time.time - StartTime < bestTime && bestTime != 0)
        {
            bestTime = Time.time;
            highTxt.text = bestTime.ToString();
        }
        StartTime = Time.time;
    }
}
