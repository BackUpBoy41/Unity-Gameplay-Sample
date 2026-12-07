using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueGraphWindow : EditorWindow
{
    public DialogueGraphView graphView;
    public string fileName = "New Dialogue";
    public TextField fileNameTextField;

    [MenuItem("Graph/DialogueGraph")]
    public static void ShowWindow()
    {
        EditorWindow window = EditorWindow.GetWindow<DialogueGraphWindow>();
        window.titleContent = new GUIContent("Dialogue Graph");

    }
    private void OnEnable()
    {
        AddGraphView();
        AddToolBar();
    }

    private void AddGraphView()
    {
        graphView = new DialogueGraphView()
        {
            name = "Dialogue Graph"
        };
        graphView.StretchToParentSize();
        rootVisualElement.Add(graphView);
    }

    private void AddToolBar()
    {

        Toolbar toolbar = new Toolbar();

        toolbar.Add(new Button(() => Save()) { text = "Save Data" });
        toolbar.Add(new Button(() => Load()) { text = "Load Data" });

        fileNameTextField = new TextField();
        fileNameTextField.SetValueWithoutNotify(fileName); // Mettre la valeur initiale
        fileNameTextField.RegisterValueChangedCallback(evt => fileName = evt.newValue);
        fileNameTextField.MarkDirtyRepaint();
        toolbar.Add(fileNameTextField);


        rootVisualElement.Add(toolbar);
    }
    public void Save()
    {
        var SaveUtility = DialogueGraphSaveSystem.GetInstance(graphView);
        SaveUtility.SaveGraph(fileName);
    }
    public void Load()
    {
        var SaveUtility = DialogueGraphSaveSystem.GetInstance(graphView);
        SaveUtility.LoadGraph(fileName);
    } 
}
