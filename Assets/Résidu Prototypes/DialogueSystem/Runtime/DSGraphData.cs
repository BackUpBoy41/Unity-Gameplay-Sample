using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DSGraphData
{
    public List<DSNodeData> nodes = new List<DSNodeData>();
    public List<DSConnectionData> connections = new List<DSConnectionData>();
}

[Serializable]
public class DSNodeData
{
    public string id;
    public string dialogueName;
    public List<string> inputPorts = new List<string>();
    public List<string> outputPorts = new List<string>();
    public string text;
    public Vector2 position;
}

[Serializable]
public class DSConnectionData
{
    public string outputNodeId;
    public string inputNodeId;
}

