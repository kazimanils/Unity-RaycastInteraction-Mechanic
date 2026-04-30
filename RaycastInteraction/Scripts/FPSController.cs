using UnityEngine;

public class FPSController : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    public float yürümeHizi = 5f;
    public float fareHassasiyeti = 2f;

    [Header("Kamera Referansý")]
    public Transform oyuncuKamerasi;

    private float dikeyBakisAcisi = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float fareX = Input.GetAxis("Mouse X") * fareHassasiyeti;
        float fareY = Input.GetAxis("Mouse Y") * fareHassasiyeti;

        transform.Rotate(Vector3.up * fareX);

        dikeyBakisAcisi -= fareY;
        dikeyBakisAcisi = Mathf.Clamp(dikeyBakisAcisi, -90f, 90f); 

        if (oyuncuKamerasi != null)
        {
            oyuncuKamerasi.localEulerAngles = new Vector3(dikeyBakisAcisi, 0f, 0f);
        }

        float hareketX = Input.GetAxis("Horizontal"); // A ve D tuþlarý
        float hareketZ = Input.GetAxis("Vertical");   // W ve S tuþlarý

        Vector3 hareket = transform.right * hareketX + transform.forward * hareketZ;

        transform.position += hareket * yürümeHizi * Time.deltaTime;
    }
}