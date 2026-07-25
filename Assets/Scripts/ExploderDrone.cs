using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[RequireComponent(typeof(BasicEnemyDetector))]
[RequireComponent(typeof(Light))]
public class ExploderDrone : NavMeshEnemy
{
    private Transform player;
    private BasicEnemyDetector detector;

    [FormerlySerializedAs("repathDelay")]
    [SerializeField]
    private float minRepathDelay;

    private float rd;

    [SerializeField]
    private float repathDistanceMultiplier;
    
    private IDetectable playerDetectable;
    
    [SerializeField]
    private float minFlashDelay;
    
    [SerializeField]
    private float flashDistanceMultiplier;

    private float fd;

    private Light warningLight;
    private LensFlareComponentSRP flare;
    
    protected override void Start()
    {
        base.Start();
        detector = GetComponent<BasicEnemyDetector>();
        player = GameObject.Find("Player").transform;
        playerDetectable = player.GetComponent<IDetectable>();
        warningLight = GetComponent<Light>();
        flare = GetComponent<LensFlareComponentSRP>();
        Assert.IsNotNull(player, "No player found!");
        detector.Targets.Add(playerDetectable, true);
        TrySetMoveTarget(player.position);
        rd = minRepathDelay;
    }
    
    private void Update()
    {
        rd -= Time.deltaTime;
        fd -= Time.deltaTime;

        if (rd <= 0 && detector.Targets[playerDetectable])
        {
            _moveTarget = player.position;
            TrySetMoveTarget(player.position);
            rd = minRepathDelay * Mathf.Clamp(repathDistanceMultiplier * Vector3.Distance(player.position, transform.position), 1f, 10f);
        }

        if (detector.Targets[playerDetectable])
        {
            if (fd <= 0)
            {
                warningLight.enabled = !warningLight.enabled;
                fd = Mathf.Clamp(minFlashDelay * flashDistanceMultiplier * Vector3.Distance(player.position, transform.position), minFlashDelay, 5f);
            }
        }
        else if (warningLight.enabled)
        {
            warningLight.enabled = false;
        }
    }
}
