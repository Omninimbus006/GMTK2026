using System;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;

public class WeaponControl : MonoBehaviour
{
    private StatsManager statsManager;
    
    public ThingInHand thingInHandRight { get; private set; }
    public ThingInHand thingInHandLeft { get; private set; } 
    public bool isCurrentlyTwoHanded { get; private set; }
    
    [SerializeField] private TextMeshProUGUI ammoCounterLeft, ammoCounterRight;
    [SerializeField] private Transform leftMountPoint;

    private float totalDamageModifier = 1f;
    private float reloadSpeedModifier = 1f;
    private float magSizeModifier = 1f;
    private float critChanceModifier = 1f;
    private float critDamageModifier = 1f;
    
    [field: SerializeField]
    public Transform FirePoint { get; private set; }
    
    private void Start()
    {
        statsManager = GetComponentInParent<StatsManager>();
        Assert.IsNotNull(statsManager, "WeaponControl has no StatsManager in parent!");
        Assert.IsNotNull(FirePoint, "Firepoint is null on WeaponControl!");
        totalDamageModifier = statsManager.GetStat(Stat.BaseDamage) * statsManager.GetStat(Stat.WeaponDamage);
        reloadSpeedModifier = statsManager.GetStat(Stat.ReloadSpeed);
        magSizeModifier = statsManager.GetStat(Stat.MagSize);
        critChanceModifier = statsManager.GetStat(Stat.CritChance);
        critDamageModifier = statsManager.GetStat(Stat.CritMultiplier);
        statsManager.OnStatModifierChanged += OnStatModifierChanged;
        // Temporary weapons for testing
        RegisterWeapon(typeof(Pistol), true);
        RegisterWeapon(typeof(SMG), false);
    }

    public void RegisterWeapon(Type thingType, bool isLeft)
    {
        PlayerInput input = GetComponentInParent<PlayerInput>();
        Assert.IsNotNull(input);
        ThingInHand thingy = (ThingInHand)gameObject.AddComponent(thingType);
        if (thingInHandLeft != null || thingInHandRight != null)
        {
            DeregisterWeapon(isLeft, thingy.isTwoHanded);
        }

        if (thingy.isTwoHanded)
        {
            isCurrentlyTwoHanded = true;
            thingInHandRight = thingy;
            input.PrimaryFire += thingInHandRight.OnFirePressed;
            input.PrimaryFireRelease += thingInHandRight.OnFireReleased;
            input.SecondaryFire += thingInHandRight.OnSecondFirePressed;
            input.SecondaryFireRelease += thingInHandRight.OnSecondFireReleased;
            thingInHandRight.ammoCounter = ammoCounterRight;
        }
        else if (isLeft)
        {
            isCurrentlyTwoHanded = false;
            thingInHandLeft = thingy;
            input.SecondaryFire += thingInHandLeft.OnFirePressed;
            input.SecondaryFireRelease += thingInHandLeft.OnFireReleased;
            thingInHandLeft.ammoCounter = ammoCounterLeft;
        }
        else
        {
            isCurrentlyTwoHanded = false;
            thingInHandRight = thingy;
            input.PrimaryFire += thingInHandRight.OnFirePressed;
            input.PrimaryFireRelease += thingInHandRight.OnFireReleased;
            thingInHandRight.ammoCounter = ammoCounterRight;
        }
        SpawnObject(isLeft,thingy.Model);
        if (thingy is Weapon weapon)
        {
            input.Reload += weapon.OnReload;
            weapon.control = this;
        }
    }

    private void SpawnObject(bool isLeft, GameObject obj)
    {
        Vector3 spawnPosition;
        if (isLeft) { spawnPosition = leftMountPoint.position; }
        else { spawnPosition = transform.position; }
        Instantiate(obj, spawnPosition, obj.transform.rotation,transform);
    }

    public void DeregisterWeapon(bool isLeft, bool isTwoHanded)
    {
        PlayerInput input = GetComponentInParent<PlayerInput>();
        Assert.IsNotNull(input);
        if (!isTwoHanded && !isCurrentlyTwoHanded)
        {
            if (isLeft && thingInHandLeft  != null)
            {
                input.SecondaryFire -= thingInHandLeft.OnFirePressed;
                input.SecondaryFireRelease -= thingInHandLeft.OnFireReleased;
                if (thingInHandLeft is Weapon weapon)
                {
                    input.Reload -= weapon.OnReload;
                }
                Destroy(thingInHandLeft); 
                thingInHandLeft = null;
            }

            if (!isLeft && thingInHandRight != null)
            {
                input.PrimaryFire -= thingInHandRight.OnFirePressed;
                input.PrimaryFireRelease -= thingInHandRight.OnFireReleased;
                if (thingInHandRight is Weapon weapon)
                {
                    input.Reload -= weapon.OnReload;
                }
                Destroy(thingInHandRight); 
                thingInHandRight = null;
            }
        }
        if(isCurrentlyTwoHanded && thingInHandRight != null )
        {
            input.PrimaryFire -= thingInHandRight.OnFirePressed;
            input.PrimaryFireRelease -= thingInHandRight.OnFireReleased;
            input.SecondaryFire -= thingInHandRight.OnSecondFirePressed;
            input.SecondaryFireRelease -= thingInHandRight.OnSecondFireReleased;
            if (thingInHandRight is Weapon weapon)
            {
                input.Reload -= weapon.OnReload;
            }
            Destroy(thingInHandRight); 
            thingInHandRight = null;
        }

        if (isTwoHanded && !isCurrentlyTwoHanded && thingInHandLeft != null)
        {
            input.SecondaryFire -= thingInHandLeft.OnFirePressed;
            input.SecondaryFireRelease -= thingInHandLeft.OnFireReleased;
            if (thingInHandLeft is Weapon weapon)
            {
                input.Reload -= weapon.OnReload;
            }
            Destroy(thingInHandLeft); 
            thingInHandLeft = null;
        }
        if (isTwoHanded && !isCurrentlyTwoHanded && thingInHandRight != null)
        {
            input.SecondaryFire -= thingInHandRight.OnFirePressed;
            input.SecondaryFireRelease -= thingInHandRight.OnFireReleased;
            if (thingInHandLeft is Weapon weapon)
            {
                input.Reload -= weapon.OnReload;
            }
            Destroy(thingInHandLeft); 
            thingInHandRight = null;
        }
    }

    private void OnStatModifierChanged(StatModifierChangedEventArgs args)
    {
        switch (args.Stat)
        {
            case Stat.BaseDamage:
            case Stat.WeaponDamage:
                totalDamageModifier = statsManager.GetStat(Stat.BaseDamage) + statsManager.GetStat(Stat.WeaponDamage);
                break;
            case Stat.ReloadSpeed:
                reloadSpeedModifier = statsManager.GetStat(Stat.ReloadSpeed);
                break;
            case Stat.MagSize:
                magSizeModifier = statsManager.GetStat(Stat.MagSize);
                break;
            case Stat.CritChance:
                critChanceModifier = statsManager.GetStat(Stat.CritChance);
                break;
            case Stat.CritMultiplier:
                critDamageModifier = statsManager.GetStat(Stat.CritMultiplier);
                break;
        }
    }
    
    public float GetDamageModifier()
    {
        return totalDamageModifier;
    }
    
    public float GetReloadSpeedModifier()
    {
        return reloadSpeedModifier;
    }

    public float GetMagSizeModifier()
    {
        return magSizeModifier;
    }

    public float GetCritChanceModifier()
    {
        return critChanceModifier;
    }
    
    public float GetCritMultiplier()
    {
        return critDamageModifier;
    }
}
