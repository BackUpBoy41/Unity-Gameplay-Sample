using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

[Serializable]
public class DialogueNodeData 
{
    public string DialogueNodeTitle;
    public string GUID;
    public string DialogueText;
    public List<string> OutputPorts = new List<string>();
    public Vector2 Position;
}
