using System.Collections;
using TMPro;
using UnityEngine;
public class NPCDialogue : MonoBehaviour
{
    public TextMeshProUGUI NpcDialogueText;

    public string[] npcDialogue =
    {
        "There are lots of scary monsters here...",
        "Help us!",
        "You're my hero!",
        "Be careful out there..."
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(ShowNPCDialogue());
        }
    }
    IEnumerator ShowNPCDialogue()
    {
        int i = Random.Range(0, npcDialogue.Length);
        NpcDialogueText.text = npcDialogue[i];
        yield return new WaitForSeconds(3f);
        NpcDialogueText.text = "";
    }
}
