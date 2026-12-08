    using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Graphs;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueGraphSaveSystem
{
    private DialogueGraphView targetGraphView;
    private Dialogue currentDialogue;

    private List<DialogueNode> Nodes => targetGraphView.nodes.ToList().Cast<DialogueNode>().ToList();
    private List<UnityEditor.Experimental.GraphView.Edge> Edges => targetGraphView.edges.ToList();


    public static DialogueGraphSaveSystem GetInstance(DialogueGraphView targetGraphView)
    {
        return new DialogueGraphSaveSystem
        {
            targetGraphView = targetGraphView,
        };
    }
    public void SaveGraph(string fileName)
    {

        var dialogue = ScriptableObject.CreateInstance<Dialogue>();

        foreach (var dialogueNode in Nodes)
        { 
            DialogueNodeData nodeData = new DialogueNodeData()
            {
                DialogueNodeTitle = dialogueNode.title,
                GUID = dialogueNode.GUID,
                DialogueText = dialogueNode.DialogueText,
                Position = dialogueNode.GetPosition().position,

            };


            dialogue.LinkDatas.Clear();

            foreach (var outputPort in dialogueNode.outputContainer.Children().OfType<Port>())
            {
                
                nodeData.OutputPorts.Add(outputPort.portName);
            }

            var connectedPorts = Edges.Where(x => x.input.node != null).ToArray();

            for (int i = 0; i < connectedPorts.Length; i++)
            {
                var outputNode = connectedPorts[i].output.node as DialogueNode;
                var inputNode = connectedPorts[i].input.node as DialogueNode;

                dialogue.LinkDatas.Add(new DialogueLinkData()
                {
                    BaseNodeGUID = outputNode.GUID,
                    PortName = connectedPorts[i].output.portName,
                    TargtetNodeGUID = inputNode.GUID,
                });
            }
            dialogue.NodeDatas.Add(nodeData);
        } 

        if (!AssetDatabase.IsValidFolder("Assets/DialogueGraph/Resources"))
            AssetDatabase.CreateFolder("Assets/DialogueGraph","Resources");

        AssetDatabase.CreateAsset(dialogue, $"Assets/DialogueGraph/Resources/{fileName}.asset");
        AssetDatabase.SaveAssets();
    }
    public void LoadGraph(string fileName)
    {
        currentDialogue = Resources.Load<Dialogue>(fileName);
        if (currentDialogue == null)
        {
            EditorUtility.DisplayDialog("OH NO !!!", $"\"{fileName}\" dialogue file does not exists!", ":(");
            return;
        }

        ClearGraph();
        RecreateNodes();
        ConnectNodes();
    }

    private void ClearGraph()
    {
        

        foreach (var node in Nodes)
        {
            Edges.Where(x => x.input.node == node).ToList().ForEach(edge => targetGraphView.RemoveElement(edge));
            targetGraphView.RemoveElement(node);

        }
    }
    private void RecreateNodes()
    {
        foreach (var nodeData in currentDialogue.NodeDatas)
        {
            var tempNode = targetGraphView.CreateNode(nodeData.Position, targetGraphView.defaultNodeSize);
            tempNode.GUID = nodeData.GUID;
            tempNode.DialogueText = nodeData.DialogueText;
            var dialogueTextField = tempNode.mainContainer.Query<TextField>().First();
            dialogueTextField.value = nodeData.DialogueText;

            tempNode.outputContainer.Clear();

            foreach (var portName in nodeData.OutputPorts)
            {
                targetGraphView.CreateOutputPort(tempNode, portName);
            }
        }
    }
    private void ConnectNodes()
    {
        foreach(var link in currentDialogue.LinkDatas)
        {

            var outputNode = Nodes.First(x => x.GUID == link.BaseNodeGUID);
            var outputPort = outputNode.outputContainer.Children().OfType<Port>().First(port => port.portName == link.PortName);

            var targetNode = Nodes.First(x => x.GUID == link.TargtetNodeGUID);
            var inputPort = (Port)targetNode.inputContainer[0];


            LinksNode(outputPort, inputPort);
        }
    }

    private void LinksNode(Port output, Port input)
    {
        var tempEdge = new UnityEditor.Experimental.GraphView.Edge
        {
            output = output,
            input = input,
        };
        tempEdge.input.Connect((tempEdge));
        tempEdge.output.Connect((tempEdge));
        targetGraphView.Add(tempEdge);
    }
}
