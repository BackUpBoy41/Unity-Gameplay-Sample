using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public class DSNode : Node
{
    public string GUID { get; set; }
    public string DialogueName { get; set; }
    public List<string> Choices { get; set; }
    public string Text { get; set; }


    public void Initialize()
    {
        GUID = Guid.NewGuid().ToString();
        DialogueName = "Dialogue Name";
        Choices = new List<string>();
        Text = "Dialogue Text";
    }

    public void Draw()
    {
        TextField dialogueNameTextField = new TextField()
        {
            value = DialogueName
        };
        titleContainer.Insert(0, dialogueNameTextField);

        Button CreateOutputButton = new Button(clickEvent:()=>AddOutputPort(this));
        CreateOutputButton.text = "create Output";
        CreateOutputButton.style.minWidth = 100;

        CreateOutputButton.style.marginLeft = 0;
        CreateOutputButton.style.marginRight = 0;

        mainContainer.Insert(1, CreateOutputButton);

        AddInputPort(this);
        AddOutputPort(this);

        VisualElement customContentContainer = new VisualElement();

        Foldout textFoldout = new Foldout()
        {
            text = "Dialogue Text"
        };

        TextField textTextField = new TextField()
        {
            value = Text
        };

        textFoldout.Add(textTextField);
        customContentContainer.Add(textFoldout);
        extensionContainer.Add(customContentContainer);



        RefreshExpandedState();
    }

    
    private void AddInputPort(DSNode node)
    {
        Port inputPort = InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(float));
        inputPort.portName = "Dialogue Input";
        node.inputContainer.Add(inputPort);

        node.RefreshPorts();
        node.RefreshExpandedState();
    }
    private void AddOutputPort(DSNode node)
    {
        Port outputPort = InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(float));
        outputPort.portName = "Dialogue Output";
        node.outputContainer.Add(outputPort);

        node.RefreshPorts();
        node.RefreshExpandedState();
    }

}

