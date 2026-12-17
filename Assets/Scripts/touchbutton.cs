using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(EventTrigger))]
public class touchbutton : MonoBehaviour
{
    public enum Aksi { Kiri, Kanan, Lompat }

    public player target;
    public Aksi aksi = Aksi.Kiri;
    public bool stopSaatLepas = true;

    void Awake()
    {
        EventTrigger trigger = GetComponent<EventTrigger>();
        if (trigger == null) trigger = gameObject.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        EventTrigger.Entry down = new EventTrigger.Entry();
        down.eventID = EventTriggerType.PointerDown;
        down.callback.AddListener(Tekan);
        trigger.triggers.Add(down);

        if (stopSaatLepas)
        {
            EventTrigger.Entry up = new EventTrigger.Entry();
            up.eventID = EventTriggerType.PointerUp;
            up.callback.AddListener(Lepas);
            trigger.triggers.Add(up);
        }
    }

    void Tekan(BaseEventData data)
    {
        if (target == null) target = FindObjectOfType<player>();
        if (target == null) return;
        if (aksi == Aksi.Kiri) target.runleft();
        else if (aksi == Aksi.Kanan) target.runright();
        else target.jump();
    }

    void Lepas(BaseEventData data)
    {
        if (target == null) target = FindObjectOfType<player>();
        if (target != null) target.stop();
    }
}
