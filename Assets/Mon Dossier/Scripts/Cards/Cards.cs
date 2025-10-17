using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "New Card", menuName = "Card")]
public class Card : ScriptableObject
{
    public string cardName;
    public string description;
    public int cost;
    public List<ClassType> classtype;
    public List<CardType> cardtype;
    public List<EffectType> effecttype;
    public Sprite cardArt;
}

public enum CardType
{
    Attack,
    Skill,
    Power
}
public enum ClassType
{
    Warrior,
    Wizard,
    Rogue
}
public enum EffectType
{
    Damage,
    Block,
    DrawCard,
    GainEnergy,
    Heal,
    Vulnerable,
    Weak,
    Strength
}