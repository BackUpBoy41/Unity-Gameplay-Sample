using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.GraphView.Port;

public class DialogueGraphView : GraphView
{

    public readonly Vector2 defaultNodeSize = new Vector2(150, 200);



    public DialogueGraphView()
    {
        AddBackground();
        AddManipulators();

    }

    private void AddManipulators()
    {
        

        SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new RectangleSelector());

        this.AddManipulator(new ContextualMenuManipulator(AddContextualMenu));

        
    }

    private void AddBackground()
    {
        GridBackground gridBackground = new GridBackground();
        gridBackground.StretchToParentSize();
        gridBackground.style.backgroundColor = new Color(51, 51, 51, 0.4f);
        Insert(0, gridBackground);
    }

    private void AddContextualMenu(ContextualMenuPopulateEvent evt)
    {
        evt.menu.ClearItems();
        evt.menu.AppendAction("Créer/Node", action => CreateNode(action.eventInfo.localMousePosition, defaultNodeSize));
    }


    
    public DialogueNode CreateNode(Vector2 mousePosition,Vector2 dimension)
    {
        int nodeCount = nodes.ToList().Count;
        DialogueNode node = new DialogueNode()
        {
            title = $"Dialogue Node {nodeCount +1 }",
            GUID = Guid.NewGuid().ToString(),
            DialogueText = "Dialogue Text"
        };

        var createOutputButton = new Button(() => CreateOutputPort(node, ""));
        createOutputButton.text = "Create Output";
        var createOutputButtonContainer = new VisualElement();
        createOutputButtonContainer.Add(createOutputButton);
        node.mainContainer.Insert(1, createOutputButtonContainer);

        var inputPort = node.InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(float));
        inputPort.portName = "Input";
        node.inputContainer.Add(inputPort);

        CreateOutputPort(node, "");

        var dialogueText = new TextField();
        dialogueText.value = node.DialogueText;
        dialogueText.RegisterValueChangedCallback(evt =>
        {
            node.DialogueText = evt.newValue;
            Debug.Log($"Updated DialogueText: {node.DialogueText}"); // Vérifie si la valeur est bien mise à jour
        });
        node.mainContainer.Add(dialogueText);

        AddElement(node);
        node.SetPosition(new Rect(mousePosition,dimension));
        return node;

    }

    public void CreateOutputPort(DialogueNode node, string portName)
    {
        var outputPort = node.InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(float));

        if (string.IsNullOrEmpty(portName))
        {
            var outputPortCount = node.outputContainer.Query("connector").ToList().Count;
            outputPort.portName = $"Choice {outputPortCount + 1}";
        }
        else
        {
            outputPort.portName = portName;
        }

        node.outputContainer.Add(outputPort);
    
        var deleteChoiceButton = new Button(() => RemoveOutport(node, outputPort))
        {
            text = "X"
        };
        outputPort.Add(deleteChoiceButton);

        node.outputContainer.Add(outputPort);
        node.RefreshExpandedState();

    }

    private void RemoveOutport(DialogueNode node, Port portToRemove)
    {

        var targetEdge = edges.ToList().Where(x => x.output.portName == portToRemove.portName && x.output.node == portToRemove.node);
        if (targetEdge.Any())
        {
            var edge = targetEdge.First();
            edge.input.Disconnect(edge);
            RemoveElement(targetEdge.First());
        }
        node.outputContainer.Remove(portToRemove);

        var outputPorts = node.outputContainer.Children().OfType<Port>().ToList();
        for (int i = 0; i < outputPorts.Count; i++)
        {
            outputPorts[i].portName = $"Choice {i + 1}";
        }
        node.RefreshPorts();
        node.RefreshExpandedState();
    }


    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        var compatiblePorts = new List<Port>();

        ports.ForEach(port =>
        {
            if (startPort != port && startPort.node != port.node)
            {
                compatiblePorts.Add(port);
            }
        });

        return compatiblePorts;
    }
}
