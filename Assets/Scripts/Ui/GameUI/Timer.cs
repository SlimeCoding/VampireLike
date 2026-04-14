using UnityEngine;
using TMPro;


public class Timer : MonoBehaviour
{
    public float MiliSec = 0;
    public static float GlobalTimeSec = 0;
    public static float GlobalTimeMin = 0;
    [SerializeField] private TMP_Text text;


    // Update is called once per frame
    void Update()
    {

        GlobalTeme();
    }
    void GlobalTeme()
    {
        //Простейший таймер, чтобы не использовать deltatime
        if (GlobalTimeMin == 15)
        {
            //заготовка для окончания уровня/спана босса/и т.д.
        }
        else
        {
            MiliSec += 1;
        }

        if (MiliSec == 120){
            MiliSec = 0;
            GlobalTimeSec += 1 ;
        }
        if(GlobalTimeSec == 60){
            GlobalTimeSec = 0;
            GlobalTimeMin += 1;
            Player.Score += 100;
        }

        //Настройка отоброжения таймера времени, чтобы выглядел адекватно
        if(GlobalTimeSec>=10 && GlobalTimeMin>=10)
        {
            text.text = $"{GlobalTimeMin}:{GlobalTimeSec}"; //11:11
        }
        else if (GlobalTimeSec >= 10 && GlobalTimeMin < 10)
        {
            text.text = $"0{GlobalTimeMin}:{GlobalTimeSec}"; //11:01
        } 
        else if (GlobalTimeSec < 10 && GlobalTimeMin >= 10)
        {
            text.text = $"{GlobalTimeMin}:0{GlobalTimeSec}"; //01:11
        } 
        else if (GlobalTimeSec < 10 && GlobalTimeMin < 10)
        {
            text.text = $"0{GlobalTimeMin}:0{GlobalTimeSec}"; //01:01
        }
    }
}
