using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "InteractablesAudio", menuName = "Scriptable Objects/InteractablesAudio")]
public class InteractablesAudio : ScriptableObject
{
    //Declare EventReferences that points to specific FMOD events by reference to a string path
    [SerializeField] private EventReference pickupHealthEvent, boxDestroyEvent;
    
    public EventReference doorEvent;

    //Method that plays a 2D FMOD event
    public void PickupHealthPlay()
    {
        if (!pickupHealthEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(pickupHealthEvent);
        }
        else
        {
            Debug.LogWarning("FMOD event missing: pickupHealth");
        }
    }

    //Method that plays a 3D FMOD event
    public void BoxDestroyPlay(Transform objTransform)
    {
        if (!boxDestroyEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(boxDestroyEvent, objTransform.position);
        }
        else
        {
            Debug.LogWarning("FMOD event missing: boxDestroy");
        }
    }

    public EventInstance DoorOpen(EventInstance eventInstance, GameObject obj)
    {
        if (!doorEvent.IsNull)
        {
            eventInstance = RuntimeManager.CreateInstance(doorEvent);
            RuntimeManager.AttachInstanceToGameObject(eventInstance, obj, obj.GetComponent<Rigidbody>());
            eventInstance.start();
        }
        
        return eventInstance;
    }

    public void DoorClose(EventInstance eventInstance)
    {
        eventInstance.keyOff();
        eventInstance.release();
        eventInstance.clearHandle();
    }
}
