using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{

    public Rigidbody2D playerRB;
    public GameObject dialogueBox;
    public GameObject continueButton;
    public float typingSpeed;
    private int index=0;
    private string[] dialogueSentences ;
    public TextMeshProUGUI textDisplay;



    // Start is called before the first frame update
    void Start()
    {
        dialogueBox.SetActive(false);
        continueButton.SetActive(false);   
    }
    public void SetSentences(string[] Sentences )
    {
        this.dialogueSentences=Sentences;
    }
    public IEnumerator TypeDialogue()
    {
        dialogueBox.SetActive(true);

        playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;

        foreach (char letter in dialogueSentences[index].ToCharArray())
        {
            textDisplay.text += letter;

            yield return new WaitForSeconds(typingSpeed);

            if (textDisplay.text == dialogueSentences[index])
            {
                continueButton.SetActive(true);
            }
        }
    }
    public void NextSentence()
    {
        Debug.Log("Inside NextSentence");
        continueButton.SetActive(false);

        if (index < dialogueSentences.Length - 1)
        {
            index++;
            textDisplay.text = "";
            StartCoroutine(TypeDialogue());
        }
        else
        {
            dialogueBox.SetActive(false);
            this.dialogueSentences = null;
            index = 0;
            playerRB.constraints = RigidbodyConstraints2D.None;
            playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
