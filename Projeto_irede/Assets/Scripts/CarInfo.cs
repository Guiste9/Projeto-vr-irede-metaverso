using UnityEngine;
using Oculus.Interaction;

public class CarInfo : MonoBehaviour
{
    [TextArea]
    public string historiaDoCarro;

    public CarInfoUI ui;

    [Header("Configurações de Áudio")]
    public bool usarTextToSpeech = true;
    public AudioClip audioDescricaoGravado;

    [Range(0.5f, 2f)]
    public float velocidadeFala = 1f;

    private Grabbable grabbable;
    private bool jaReproduziu = false;

    void Start()
    {
        Debug.Log("🚗 CarInfo Start no objeto: " + gameObject.name);

        grabbable = GetComponent<Grabbable>();

        // VERIFICAÇÕES CRÍTICAS
        if (grabbable == null)
        {
            Debug.LogError("❌ GRABBABLE NULL em " + gameObject.name);
        }
        else
        {
            Debug.Log("✅ Grabbable OK em " + gameObject.name);
        }

        if (ui == null)
        {
            Debug.LogError("❌ UI NULL em " + gameObject.name + " - ARRASTE O CANVAS NO INSPECTOR!");
        }
        else
        {
            Debug.Log("✅ UI OK em " + gameObject.name);

            if (ui.panel == null)
            {
                Debug.LogError("❌ UI.PANEL NULL!");
            }
            else
            {
                Debug.Log("✅ UI.Panel OK: " + ui.panel.name);
            }

            if (ui.audioSource == null)
            {
                Debug.LogError("❌ UI.AudioSource NULL!");
            }
            else
            {
                Debug.Log("✅ UI.AudioSource OK");
            }
        }

        if (audioDescricaoGravado == null)
        {
            Debug.LogWarning("⚠️ Nenhum áudio configurado em " + gameObject.name);
        }
        else
        {
            Debug.Log("✅ Áudio OK: " + audioDescricaoGravado.name);
        }
    }

    void Update()
    {
        if (grabbable != null && ui != null)
        {
            if (grabbable.SelectingPointsCount > 0)
            {
                Debug.Log("✋ SEGURANDO " + gameObject.name);

                // TENTA MOSTRAR O PAINEL
                Debug.Log("📋 Chamando MostrarInfo...");
                ui.MostrarInfo(historiaDoCarro);
                Debug.Log("📋 MostrarInfo chamado! Panel ativo? " + ui.panel.activeSelf);

                if (!jaReproduziu)
                {
                    Debug.Log("🎵 Vai reproduzir áudio...");
                    ReproducirAudio();
                    jaReproduziu = true;
                }
            }
            else
            {
                if (jaReproduziu)
                {
                    Debug.Log("👋 Soltou " + gameObject.name);
                    ui.EsconderInfo();
                    PararAudio();
                    jaReproduziu = false;
                }
            }
        }
    }

    void ReproducirAudio()
    {
        Debug.Log("🔊 ReproducirAudio() chamado");

        if (audioDescricaoGravado == null)
        {
            Debug.LogWarning("⚠️ Nenhum áudio configurado");
            return;
        }

        if (ui.audioSource == null)
        {
            Debug.LogError("❌ AudioSource está NULL no UI!");
            return;
        }

        Debug.Log("▶️ Tocando áudio: " + audioDescricaoGravado.name);

        // FORÇA CONFIGURAÇÕES
        ui.audioSource.Stop();
        ui.audioSource.enabled = true;
        ui.audioSource.mute = false;
        ui.audioSource.volume = 1f;

        // USA O MESMO MÉTODO QUE FUNCIONOU NO TESTE
        ui.audioSource.PlayOneShot(audioDescricaoGravado);

        Debug.Log("✅ PlayOneShot executado!");
    }

    void PararAudio()
    {
        if (ui.audioSource != null && ui.audioSource.isPlaying)
        {
            Debug.Log("⏹️ Parando áudio");
            ui.audioSource.Stop();
        }
    }
}