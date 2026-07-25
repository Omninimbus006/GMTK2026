using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Rendering;

public class Pistol:Weapon
{
    public override float baseDmg { get; } = 10;
    public override Rarity Rarity { get; } = Rarity.Common;
    public override bool isTwoHanded { get; } = false;
    public override float ammoAndDurability { get; set; } = 85;
    public override float magSize { get; } = 17;
    public override float timeBetweenShots { get; } = 0.5f;
    public override float reloadTime { get; protected set; } = 2f;
    [field: SerializeField]
    public override GameObject hitEffect { get; protected set; }
    public override float Inaccuracy { get; } = 0.01f;
    public override int numberOfShots { get; } = 1;
    public override float currentMag { get; set; } = 17;
    private GameObject loadedModel;
    public override GameObject Model => loadedModel;
    private void Awake()
    {
        loadedModel = Resources.Load<GameObject>("WeaponModels/Pistol");
    }
}
public class SMG:Weapon
{
    public override float baseDmg { get; } = 6;
    public override Rarity Rarity { get; } = Rarity.Uncommon;
    public override bool isTwoHanded { get; } = false;
    public override float ammoAndDurability { get; set; } = 240;
    public override float magSize { get; } = 30;
    public override float timeBetweenShots { get; } = 0.2f;
    public override float reloadTime { get; protected set; } = 3.5f;
    [field: SerializeField]
    public override GameObject hitEffect { get; protected set; }
    public override float Inaccuracy { get; } = 0.05f;
    public override int numberOfShots { get; } = 1;
    public override float currentMag { get; set; } = 30;
    private GameObject loadedModel;
    public override GameObject Model => loadedModel;
    private void Awake()
    {
        loadedModel = Resources.Load<GameObject>("WeaponModels/SMG");
    }
}