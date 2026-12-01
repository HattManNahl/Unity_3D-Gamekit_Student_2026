using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foley sounds")] 
    public EventReference footstepEvent;
    public EventReference jumpEvent;
    public EventReference landEvent;

    [Header("Attack sounds")] 
    public EventReference meleeAttack;

    [Header("DamageSound")] 
    public EventReference damageEvent;
}
