using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EllenAudio : MonoBehaviour
{

    public CharacterAudio ellenAudioData;
    
    private EventInstance meleeInstance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAudioPlay(int comboValue, GameObject meleeObj)
    {
        //Initializes the meleeInstance with reference to the MeleeAttack EventReference that is held by ellenAudioData
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioData.meleeAttack);
        
        //Attaches the newly created EventInstance to a unique GameObject that is received to the Method 
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);
        
        //Sets the FMOD Parameter by reference to its name, and sets it with the unique value from each animation clip
        meleeInstance.setParameterByName("ComboValue", comboValue);

        //Starts/Plays the EventInstance
        meleeInstance.start();

        //Releases all the resources connected to this EventInstance
        meleeInstance.release();
        meleeInstance.clearHandle();
        
        //Debug.Log("Combo is: " + comboValue);
    }

    public void PlaySoundAtPosition(EventReference eventReference, GameObject obj)
    {
        RuntimeManager.PlayOneShotAttached(eventReference, obj);
    }

    public void PlaySoundWithParameters(EventReference eventReference, string parameterName, float parameterValue, GameObject obj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
        RuntimeManager.AttachInstanceToGameObject(eventInstance, obj);
        eventInstance.setParameterByName(parameterName, parameterValue);
        eventInstance.start();
        eventInstance.release();
    }
}
