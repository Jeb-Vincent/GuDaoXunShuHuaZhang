using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class DoorOpenNow : MonoBehaviour
{
    private Animator door;
    public PlayableDirector doorTimeLine;
    private float duration = 5.5f;
    // Start is called before the first frame update
    void Start()
    {
        door = GetComponent<Animator>();
        doorTimeLine.Stop();
    }

    public void DoorOpen()
    {
        door.SetBool("OpenNow", true);
    }

    public void DoorOpenLater()
    {
        Invoke(nameof(DoorOpen), duration);
    }
}
