using System.Collections;
using UnityEngine;

public class BossCoreExposure : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] BossHealth bossHealth;
    [SerializeField] Renderer coreRenderer;

    [Header("Core Materials")]
    [SerializeField] Material protectedMaterial;
    [SerializeField] Material exposedMaterial;

    [Header("Exposure Settings")]
    [SerializeField] float exposureDuration = 4f;

    public bool IsExposed { get; private set; }

    void Start()
    {
        CloseCore();
    }

    public IEnumerator ExposeCore()
    {
        IsExposed = true;

        bossHealth.SetCoreExposed(true);
        coreRenderer.material = exposedMaterial;

        Debug.Log("TITAN-09: Energy core exposed!");

        yield return new WaitForSeconds(exposureDuration);

        CloseCore();
    }

    void CloseCore()
    {
        IsExposed = false;

        bossHealth.SetCoreExposed(false);
        coreRenderer.material = protectedMaterial;

        Debug.Log("TITAN-09: Energy core protected!");
    }

    public void ResetCore()
    {
        CloseCore();
    }
}