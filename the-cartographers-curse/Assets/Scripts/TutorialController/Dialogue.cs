using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Dialogue
{
    public int textID = 0;
    [TextArea(3, 10)]
    public string[] tutorialDialogue;
}
