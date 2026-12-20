using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class DSEditorWindow : EditorWindow
{
    private DSGraphView graphView;
    private string fileName = "New Narrative";
    [MenuItem("Graph/DSEditorWindowTest")]
    public static void ShowWindow()
    {
        DSEditorWindow wnd = GetWindow<DSEditorWindow>();
        wnd.titleContent = new GUIContent("Dialogue Graph ");
    }

    private void OnEnable()
    {
        AddGraphView();
        GenerateToolBar();
        //graphView.LoadGraph();
    }
    private void OnDisable()
    {
        //graphView.SaveGraph();
    }
    private void AddGraphView()
    {
        graphView = new DSGraphView();
        graphView.StretchToParentSize();
        rootVisualElement.Add(graphView);

    }

    private void GenerateToolBar()
    {
        var ToolBar = new Toolbar();

        var fileNameTextField = new TextField("File Name");
        fileNameTextField.SetValueWithoutNotify("New Narrative");
        fileNameTextField.MarkDirtyRepaint();
        fileNameTextField.RegisterValueChangedCallback(evt => fileName = evt.newValue);
        
        ToolBar.Add(new Button(() => SaveData()) { text = "Save Data"});
        ToolBar.Add(new Button(() => LoadData()) { text = "Load Data"});


        ToolBar.Add(fileNameTextField);

        rootVisualElement.Add(ToolBar);
    }

    private void SaveData()
    {

    }
    private void LoadData()
    {

    }
}

