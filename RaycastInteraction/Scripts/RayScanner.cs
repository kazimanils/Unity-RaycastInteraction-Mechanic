using UnityEngine;
using TMPro; 

public class RayScanner : MonoBehaviour
{
    [Header("Raycast Ayarlarý")]
    public float menzil = 15f; 

    [Header("Arayüz")]
    public TextMeshProUGUI objeIsmiText;

    void Update()
    {
        ObjeTara();
    }

    void ObjeTara()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, menzil))
        {
            // Çarptýðý objenin Inspector'daki adýný alýyoruz
            string bakilanObje = hit.collider.gameObject.name;

            if (objeIsmiText != null)
            {
                objeIsmiText.text = "Kimlik: " + bakilanObje;
            }

            Debug.DrawLine(ray.origin, hit.point, Color.green);
        }
        else
        {
            // Iþýn boþluða gidiyorsa yazýyý temizle
            if (objeIsmiText != null)
            {
                objeIsmiText.text = "Hedef aranýyor...";
            }
        }
    }
}