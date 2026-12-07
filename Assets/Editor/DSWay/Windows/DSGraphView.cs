using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.YamlDotNet.Core;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using System.IO;
using UnityEditor;
using UnityEditor.UIElements;


public class DSGraphView : GraphView
{

    public DSGraphView()
    {
        AddGridBackground();
        SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new RectangleSelector());

    }
    public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
    {
        evt.menu.ClearItems();

        evt.menu.AppendAction("Créer Node", action => CreateNode(action.eventInfo.localMousePosition));
    }
    private void CreateNode(Vector2 mousePosition)
    {
        DSNode node = new DSNode();
        node.Initialize();
        node.Draw();
        node.SetPosition(new Rect(mousePosition, Vector2.zero));
        AddElement(node);
    }


    private void AddGridBackground()
    {
        GridBackground gridBackground = new GridBackground();

        gridBackground.StretchToParentSize();
        Insert(0, gridBackground);
        StyleSheet styleSheet = (StyleSheet)EditorGUIUtility.Load("DialogueSystem/DSGraphViewStyles.uss");
        styleSheets.Add(styleSheet);
    }

    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {

        var compatiblePort = new List<Port>();
        ports.ForEach(Port =>
        {

            if (startPort != Port && startPort.node != Port.node)
            {
                compatiblePort.Add(Port);
            }
        });
        return compatiblePort;
    }
}
