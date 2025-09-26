using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private GameObject visualCue;

    [SerializeField] private TextAsset inkJSON;

    private bool isPlayerInRange;

    private void Awake()
    {

    }

    private void Update()
    {
        if (isPlayerInRange && !DialogueManager.GetInstance().dialogueIsPlaying)
        {
            visualCue.SetActive (true);

            if (Input.GetKeyDown(KeyCode.E)) //Cambiar al Input System
            {
                DialogueManager.GetInstance().EnterDialogueMode(inkJSON);
            }
        }
        else
        {
            visualCue.SetActive (false);
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "Player")
        {
            isPlayerInRange = true;

        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (coll.tag == "Player")
        {
            isPlayerInRange = false;

        }
    }
}
