using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public class Dialogue : ScriptableObject
{
    public List<DialogueNodeData> NodeDatas = new List<DialogueNodeData>();
    public List<DialogueLinkData> LinkDatas = new List<DialogueLinkData>();

}
