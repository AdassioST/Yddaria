using Ink.Parsed;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Ink.Runtime;
using UnityEngine.EventSystems;
using UnityEngine.SearchService;
using Unity.PlasticSCM.Editor.WebApi;
using System.Runtime.CompilerServices;

public class DialogueManager : MonoBehaviour
{
    private static DialogueManager instance;

    private DialogueVariables dialogueVariables;

    private InkExternalFunctions inkExternalFunctions;

    [SerializeField] private float typingSpeed = 0.04f;

    [SerializeField] private GameObject dialoguePanel, continueIcon;

    [SerializeField] private TextMeshProUGUI dialogueText, displayNameText;

    [SerializeField] private GameObject[] choices;

    [SerializeField] private Animator portraitAnimator;

    [SerializeField] private TextAsset loadGlobalsJSON;

    private TextMeshProUGUI[] choicesText;

    public UnityEvent OnDialogueBegin, OnDialogueDone;

    private Ink.Runtime.Story currentStory;

    private Animator layoutAnimator;

    private Coroutine displayLineCoroutine;

    private bool canContinueToNextLine;

    public bool dialogueIsPlaying { get; private set; }

    private const string SPEAKER_TAG = "speaker", PORTRAIT_TAG = "portrait", LAYOUT_TAG = "layout", AUDIO_TAG = "audio";

    [SerializeField] private DialogueAudioInfoSO defaultAudioInfo;

    [SerializeField] private DialogueAudioInfoSO[] audioInfos;

    [SerializeField] private bool makeAudioPredictable = true;

    private DialogueAudioInfoSO currentAudioInfo;

    private AudioSource audioSource;

    private Dictionary<string, DialogueAudioInfoSO> audioInfoDictionary;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("There is more than one Dialogue Manager in the scene");
        }

        instance = this;

        dialogueVariables = new DialogueVariables(loadGlobalsJSON);

        inkExternalFunctions = new InkExternalFunctions();

        audioSource = this.gameObject.AddComponent<AudioSource>();

        currentAudioInfo = defaultAudioInfo;
    }

    public static DialogueManager GetInstance()
    {
        return instance;
    }

    private void Start()
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);

        layoutAnimator = dialoguePanel.GetComponent<Animator>();

        //Renderizar todas las opciones de texto

        choicesText = new TextMeshProUGUI[choices.Length];

        int index = 0;

        foreach(GameObject choice in choices)
        {
            choicesText[index] = choice.GetComponentInChildren<TextMeshProUGUI>();
            index++;
        }

        InitializeAudioInfoDictionary();
    }

    private void Update()
    {
        if (!dialogueIsPlaying)
        {
            return;
        }

        if (canContinueToNextLine && currentStory.currentChoices.Count == 0 && Input.GetKeyDown(KeyCode.Space))
        {
            ContinueStory();
        }
    }
    
    private void InitializeAudioInfoDictionary()
    {
        audioInfoDictionary = new Dictionary<string, DialogueAudioInfoSO>();

        audioInfoDictionary.Add(defaultAudioInfo.id, defaultAudioInfo);

        foreach (DialogueAudioInfoSO audioInfo in audioInfos)
        {
            audioInfoDictionary.Add(audioInfo.id, audioInfo);
        }

    }

    private void SetCurrentAudioInfo(string id)
    {
        DialogueAudioInfoSO audioInfo = null;

        audioInfoDictionary.TryGetValue(id, out audioInfo);

        if (audioInfo != null)
        {
            this.currentAudioInfo = audioInfo;
        }

        else
        {
            Debug.LogWarning("Failed to find dialogue audio info for ID: " + id);
        }
    }

    public void EnterDialogueMode(TextAsset inkJSON)
    {

        //AÑADIR AQUI EL QUE VOLTEE A VER AL NPC CON EL QUE SE HABLA

        OnDialogueBegin?.Invoke();
        currentStory = new Ink.Runtime.Story(inkJSON.text);

        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);

        dialogueVariables.StartListening(currentStory);

        inkExternalFunctions.Bind(currentStory);

        //AÑADIR ACÁ EL DEFAULT
        displayNameText.text = "???";
        portraitAnimator.Play("default");
        layoutAnimator.Play("right");


        ContinueStory();

    }

    private void ExitDialogueMode()
    {
        dialogueVariables.StopListening(currentStory);

        inkExternalFunctions.Unbind(currentStory);

        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);

        dialogueText.text = "";

        //TURN TO DEFAULT AUDIO 
        SetCurrentAudioInfo(defaultAudioInfo.id);

    }

    private void ContinueStory()
    {
        if (currentStory.canContinue)
        {
            if (displayLineCoroutine != null)
            {
                StopCoroutine(displayLineCoroutine);
            }
            string nextLine = currentStory.Continue();

            HandleTags(currentStory.currentTags);

            displayLineCoroutine = StartCoroutine(DisplayLine(nextLine));

        }

        else
        {
            ExitDialogueMode();
            OnDialogueDone?.Invoke();
        }
    }

    private IEnumerator DisplayLine(string line)
    {
        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;

        continueIcon.SetActive(false);
        HideChoices();

        canContinueToNextLine = false;

        foreach (char letter in line.ToCharArray())
        {
            //CAMBIAR ESTO AL NEW INPUT SYSTEM

            if (Input.GetKeyDown(KeyCode.Space))
            {
                dialogueText.maxVisibleCharacters = line.Length;
                break;
            }

            PlayDialogueSound(dialogueText.maxVisibleCharacters, dialogueText.text[dialogueText.maxVisibleCharacters]);

            dialogueText.maxVisibleCharacters++;

            yield return new WaitForSeconds(typingSpeed);
        }

        continueIcon.SetActive(true);

        DisplayChoices();

        canContinueToNextLine = true;
    }

    private void HandleTags(List<string> currentTags)
    {
        foreach (string tag in currentTags)
        {
            string[] splitTag = tag.Split(':');
            
            if(splitTag.Length != 2)
            {
                Debug.LogError("Tag could not be appropriately parsed: " + tag);
            }

            string tagKey = splitTag[0].Trim();
            string tagValue = splitTag[1].Trim();

            switch(tagKey)
            {
                case SPEAKER_TAG:
                    displayNameText.text = tagValue;

                    break;

                case PORTRAIT_TAG:
                    portraitAnimator.Play(tagValue);

                    break;

                case LAYOUT_TAG:
                    layoutAnimator.Play(tagValue);

                    break;

                case AUDIO_TAG:
                    SetCurrentAudioInfo(tagValue);

                    break;


                default:
                    Debug.LogWarning("Tag came in but is not currently being handled:" + tag);
                    break;
            }

        }
    }

    private void DisplayChoices()
    {
        List<Ink.Runtime.Choice> currentChoices = currentStory.currentChoices;

        if (currentChoices.Count > choices.Length)
        {
            Debug.LogError("More choices were given than the UI can support. Number of choices given: " + currentChoices.Count);
        }

        int index = 0;

        foreach(Ink.Runtime.Choice choice in currentChoices)
        {
            choices[index].gameObject.SetActive(true);

            choicesText[index].text = choice.text;

            index++;
        }

        for (int i = index; i < choices.Length; i++)
        {
            choices[i].gameObject.SetActive(false);
        }

        StartCoroutine(SelectFirstChoice());
    }

    private void HideChoices()
    {
        foreach(GameObject choiceButton in choices)
        {
            choiceButton.SetActive(false);
        }
    }
    private IEnumerator SelectFirstChoice()
    {
        EventSystem.current.SetSelectedGameObject(null);

        yield return new WaitForEndOfFrame();

        EventSystem.current.SetSelectedGameObject(choices[0].gameObject);

    }

    public void MakeChoice(int choiceIndex)
    {

        if (canContinueToNextLine)
        {
            currentStory.ChooseChoiceIndex(choiceIndex);
            ContinueStory();

        }

    }

    public Ink.Runtime.Object GetVariableState(string variableName)
    {
        Ink.Runtime.Object variableValue = null;

        dialogueVariables.variables.TryGetValue(variableName, out variableValue);

        if (variableValue == null)
        {
            Debug.LogWarning("Ink Variable was found to be null: " + variableName);
        }

        return variableValue;
    }

    public void OnApplicationQuit()
    {
        if(dialogueVariables != null)
        {
            dialogueVariables.SaveVariables();

        }
    }

    private void PlayDialogueSound(int currentDisplayedCharacterCount, char currentCharacter)
    {
        //DECLARE ALL VARIABLES FROM DIALOGUE AUDIO INFO SO

        AudioClip[] dialogueTypingSoundClips = currentAudioInfo.dialogueTypingSoundClips;
        int frequencyLevel = currentAudioInfo.frequencyLevel;

        float minPitch = currentAudioInfo.minPitch;
        float maxPitch = currentAudioInfo.maxPitch;

        bool stopAudioSource = currentAudioInfo.stopAudioSource;

        if (currentDisplayedCharacterCount % frequencyLevel == 0) //HOW OFTEN THE SOUND PLAYS AT THE RATE OF FREQUENCY LEVEL
        {
            if (stopAudioSource)
            {
                audioSource.Stop();
            }

            AudioClip soundClip = null;
            
            //PREDICT AUDIO FROM HASHMAPS
            if (makeAudioPredictable)
            {
                int hashCode = currentCharacter.GetHashCode();

                //Sound Clip
                int predictableIndex = hashCode % dialogueTypingSoundClips.Length;
                soundClip = dialogueTypingSoundClips[predictableIndex];

                //Pitch
                int minPitchInt = (int)(minPitch * 100);
                int maxPitchInt = (int)(maxPitch * 100);

                int pitchRangeInt = maxPitchInt - minPitchInt;

                if (pitchRangeInt != 0)
                {
                    int predictablePitchInt = (hashCode % pitchRangeInt) + minPitchInt;

                    float preditablePitch = predictablePitchInt / 100f;

                    audioSource.pitch = preditablePitch;
                }

                else
                {
                    audioSource.pitch = minPitch;
                }
            }

            //IF NOT PREDUCTABLE, RANDOMIZE AUDIO
            else
            {
                //Sound Clip
                int randomIndex = Random.Range(0, dialogueTypingSoundClips.Length);
                soundClip = dialogueTypingSoundClips[randomIndex];

                //Pitch
                audioSource.pitch = Random.Range(minPitch, maxPitch);
            }

            audioSource.PlayOneShot(soundClip);
        }
    }
}
