using UnityEngine;

public class EskiKontrol : MonoBehaviour
{
    // Karakterin hareket hızını belirleyen değişken
    public float hiz = 2f;
    // Karakterin zıplama kuvvetini belirleyen değişken
    public float ziplama = 4f;

    // Nesnenin fizik özelliklerine erişmek için kullanılan Rigidbody bileşeni
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space)) {
            Debug.Log("Space tuşuna basıyorum.");
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space tuşuna bastığım an");
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            Debug.Log("Space tuşuna basmayı bıraktığım an");
        }

        if (Input.anyKeyDown) 
        {
            Debug.Log("Herhangi bir tuşa bastım.");        
        }

        // Fare sağ tıkına basılı tutulduğu sürece çalışır (0: Sol, 1: Sağ, 2: Orta)
        if (Input.GetMouseButton(1)) {
            Debug.Log("Sağ Tık!");
        }

        // Yatay eksen (A-D veya Sağ-Sol ok tuşları) değerini alır (-1 ile 1 arası)
        float sagSol = Input.GetAxis("Horizontal");
        // Dikey eksen (W-S veya Yukarı-Aşağı ok tuşları) değerini alır (-1 ile 1 arası)
        float ileriGeri = Input.GetAxis("Vertical");

        // Alınan eksen değerlerini konsola yazdırır
        Debug.Log($"SagSol: {sagSol}, IleriGeri: {ileriGeri}");

        // Nesneyi belirlenen yönlerde, hız ve zamana (Time.deltaTime) bağlı olarak hareket ettirir
        transform.Translate(new Vector3(sagSol, 0f, ileriGeri) * hiz * Time.deltaTime);

        // Unity'nin Input Manager'ındaki "Jump" (genelde Space) eksen değerini alır
        float ziplamaDeger = Input.GetAxis("Jump");

        // Rigidbody kullanarak nesneye yukarı yönlü bir fiziksel kuvvet uygular
        rb.AddForce(Vector3.up * ziplamaDeger * ziplama);
    }
}
