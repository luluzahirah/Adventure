using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class grounddetector : MonoBehaviour
{
    public player target;

    private readonly HashSet<Collider2D> kontak = new HashSet<Collider2D>();

    void Awake()
    {
        if (target == null) target = FindObjectOfType<player>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Tambah(other);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Kurang(other);
    }

    void OnCollisionEnter2D(Collider2D other)
    {
        Tambah(other);
    }

    void OnCollisionExit2D(Collider2D other)
    {
        Kurang(other);
    }

    void Tambah(Collider2D other)
    {
        if (!Valid(other)) return;
        kontak.Add(other);
        Refresh();
    }

    void Kurang(Collider2D other)
    {
        if (other == null || !kontak.Remove(other)) return;
        Refresh();
    }

    bool Valid(Collider2D other)
    {
        if (other == null || target == null) return false;
        if (other.gameObject == target.gameObject) return false;
        return !other.isTrigger;
    }

    void Refresh()
    {
        if (target != null) target.isground = kontak.Count > 0;
    }

    void OnDisable()
    {
        kontak.Clear();
        if (target != null) target.isground = false;
    }
}
