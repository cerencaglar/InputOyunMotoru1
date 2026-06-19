using System;
using UnityEngine;

public class KameraKontrol : MonoBehaviour
{
    public Transform karakter;
    public float fareHassasiyeti = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Fareyi oyun ekranına kilitler ve gizler
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // Sadece yatay eksendeki fare hareketini alıyoruz
        float mouseX = Input.GetAxis("Mouse X") * fareHassasiyeti * Time.deltaTime;

        //Debug.Log($"Fare X hareketi: {mouseX}");

        // Karakteri sadece dikey eksen (Y ekseni) etrafında döndürüyoruz (Sağa-Sola)
        karakter.Rotate(Vector3.up * mouseX);
    }
}
