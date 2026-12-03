using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EllenAudio : MonoBehaviour
{
    public CharacterAudioData ellenAudioData;

    //Declaring a EventInstance that will be used for updating parameters for the melee event
    private EventInstance meleeInstance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAttackPlay(int comboValue, GameObject meleeObj)
    {
        //Creates and initializes the EventInstance with reference to the melee EventReference stored in EllenAudioData
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioData.meleeEvent);
        
        //Attaches the EventInstance meleeInstance to the GameObject that the Method receives
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);

        //Set the FMOD parameter by its specific name, and the specific comboValue that is being fed to the method
        meleeInstance.setParameterByName("ComboValue", comboValue);

        //Starts/Plays the FMOD event
        meleeInstance.start();

        //Releases the meleeInstance from memory
        meleeInstance.release();

        //Debug.Log("Play Melee Combo: " + comboValue);
    }

    public void FootstepAudioPlay(GameObject footObj)
    {
        
        RaycastHit hit;
        if (Physics.Raycast(footObj.transform.position, Vector3.down, out hit, 1f))
        {
            Debug.Log("Footstep on: " + hit.collider.tag);
            Debug.DrawRay(footObj.transform.position, Vector3.down*1, Color.green, 1f);

            EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.footstepEvent);
            RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
            /*switch (hit.collider.tag)
            {
                case "Grass":
                    eventInstance.setParameterByName("SurfaceType", 0f);
                    break;
                case "Dirt":
                    eventInstance.setParameterByName("SurfaceType", 1f);
                    break;
                default:
                    eventInstance.setParameterByName("SurfaceType", 0f);
                    break;
            }
            */
            eventInstance.setParameterByNameWithLabel("SurfaceType", hit.collider.tag);
            eventInstance.start();
            eventInstance.release();
        }
        else
        {
            Debug.Log("No hit...");
            Debug.DrawRay(footObj.transform.position, Vector3.down*1, Color.red, 5f);
        }
    }
}
