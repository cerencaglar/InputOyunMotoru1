using UnityEngine;
using UnityEngine.InputSystem; // Yeni Input System kütüphanesini kullanmak için gerekli

public class YeniKontrol : MonoBehaviour
{  // Unity içinden atanan, tüm giriş tanımlamalarını (Move, Jump vb.) içeren dosya
    public InputActionAsset girdiler;

    // Hareket ve zıplama için tanımlanan özel giriş aksiyonları
    InputAction hareket;
    InputAction ziplama;

    // Klavyeden gelen X ve Y (sağ-sol, ileri-geri) bilgisini tutan vektör
    Vector2 hareketDegeri;
    // Fiziksel işlemler için Rigidbody bileşeni
    Rigidbody rb;

    public float hiz = 5f;
    public float ziplamaGucu = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Input.GetKey(KeyCode.Space))
        {
            Debug.Log("Space tuşuna basıyorum.");
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space tuşuna bastığım an");
        }*/


        if (Keyboard.current.spaceKey.isPressed)
        {
            Debug.Log("Space tuşuna basıyorum.");
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Space tuşuna bastığım an");
        }

        // InputAction üzerinden gelen Vector2 değerini (W,A,S,D gibi) okur
        hareketDegeri = hareket.ReadValue<Vector2>();

        Debug.Log($"Hareket Değeri: {hareketDegeri}");

        // Okunan değere göre nesneyi hareket ettirir (X: sağ-sol, Y: ileri-geri ekseni olarak Vector3'e aktarılır)
        transform.Translate(new Vector3(hareketDegeri.x, 0f, hareketDegeri.y) * hiz * Time.deltaTime);

        // Eğer zıplama aksiyonu tetiklendiyse (Jump tuşuna basıldıysa)
        if (ziplama.triggered)
        {
            Debug.Log("Zıplama tetiklendi.");

            // Karakteri ani bir kuvvetle (Impulse) yukarı doğru fırlatır
            rb.AddForce(Vector3.up * ziplamaGucu, ForceMode.Impulse);
        }

    }
    // Script veya nesne aktif olduğunda çalışır
    private void OnEnable()
    {
        // "Player" isimli aksiyon haritasını (Action Map) kullanıma açar
        girdiler.FindActionMap("Player").Enable();

        // Harita içindeki "Move" (Hareket) aksiyonunu değişkene bağlar
        hareket = InputSystem.actions.FindAction("Move");
        // Harita içindeki "Jump" (Zıplama) aksiyonunu değişkene bağlar
        ziplama = InputSystem.actions.FindAction("Jump");

    
    }
    // Script veya nesne devre dışı kaldığında çalışır
    private void OnDisable()
    {
        // Performans ve hataları önlemek için aksiyon haritasını kapatır
        girdiler.FindActionMap("Player").Disable();
    }
}
