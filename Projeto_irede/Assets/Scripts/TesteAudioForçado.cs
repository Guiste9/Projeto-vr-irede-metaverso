using UnityEngine;

public class TesteAudioForçado : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clip;

    void Start()
    {
        Invoke("TocarAgora", 2f);
    }

    void TocarAgora()
    {
        Debug.Log("🔊 TESTE: Tocando áudio FORÇADO em 2 segundos");

        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
            Debug.Log("✅ Áudio tocou! Se não ouviu, problema é de configuração de áudio");
        }
        else
        {
            Debug.LogError("❌ AudioSource ou Clip está NULL");
        }
    }
}