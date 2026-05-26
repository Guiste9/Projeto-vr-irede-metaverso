using TMPro;
using UnityEngine;

public class CarInfoUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI texto;
    public AudioSource audioSource; // Adicione isto!

    public void MostrarInfo(string info)
    {
        Debug.Log("🔍 MostrarInfo chamado! panel null? " + (panel == null)
                + " | panel name: " + panel?.name
                + " | ativo antes: " + panel.activeSelf);

        panel.SetActive(true);
        texto.text = info;

        Debug.Log("✅ Panel após SetActive: " + panel.activeSelf);
    }

    public void EsconderInfo()
    {
        panel.SetActive(false);
    }
}