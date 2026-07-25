using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.Assertions;

[RequireComponent(typeof(CinemachineImpulseSource))]
public class PlayerDamageController : DamageController
{
    [SerializeField]
    private CinemachineImpulseSource impulseSource;

    [SerializeField]
    private GameObject gameOverScreen;

    private float timeScale = 1;
    
    [field: SerializeField]
    public float Regen { get; private set; }

    protected override void Start()
    {
        base.Start();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        Assert.IsNotNull(gameOverScreen, "GameOverScreen was null!");
        Regen = statsManager.GetStat(Stat.Regen);
    }

    /// <inheritdoc />
    protected override void Internal_Damage(float amount, EffectSource source)
    {
        base.Internal_Damage(amount, source);
        impulseSource.GenerateImpulse();
    }

    /// <inheritdoc />
    protected override void Internal_Destroy(EffectSource source)
    {
        base.Internal_Destroy(source);
        gameOverScreen.SetActive(true);
        StartCoroutine(FadeOut(5f));
    }
    
    private IEnumerator FadeOut(float duration)
    {
        while (timeScale > 0)
        {
            timeScale -= 0.01f;
            yield return new WaitForSecondsRealtime(duration * 0.01f);
        }
    }

    private void Update()
    {
        if (Regen > 0f && HP < MaxHP)
        {
            Internal_Repair(Regen * Time.deltaTime, new EffectSource(SourceType.Special, gameObject));
        }
    }
    
    protected override void OnStatChanged(StatModifierChangedEventArgs args)
    {
        base.OnStatChanged(args);
        if (args.Stat == Stat.Regen)
        {
            Regen = statsManager.GetStat(Stat.Regen);
        }
    }
}
