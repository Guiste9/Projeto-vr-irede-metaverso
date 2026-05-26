using UnityEngine;
using Oculus.Interaction;

public class TesteGrabbable : MonoBehaviour
{
    private Grabbable grabbable;

    void Start()
    {
        grabbable = GetComponent<Grabbable>();

        if (grabbable == null)
        {
            Debug.LogError("❌ GRABBABLE NÃO ENCONTRADO!");
        }
        else
        {
            Debug.Log("✅ Grabbable encontrado!");
        }
    }

    void Update()
    {
        if (grabbable != null)
        {
            if (grabbable.SelectingPointsCount > 0)
            {
                Debug.Log("🟢 OBJETO SENDO SEGURADO! Count: " + grabbable.SelectingPointsCount);
            }
        }
    }
}