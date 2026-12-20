using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GameEvent))]
public class GameEventEditor : Editor
{
    public override void OnInspectorGUI()
    {
        GameEvent gameEvent = (GameEvent)target;

        // Affiche les informations du GameEvent classique
        //DrawDefaultInspector();

        // Affiche les listeners enregistrés dans la liste
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Registered Listeners", EditorStyles.boldLabel);

        foreach (var listener in gameEvent.listeners)
        {
            if (listener != null)
            {
                EditorGUILayout.ObjectField(listener, typeof(GameEventListener), true);
            }
        }

        // Met à jour l'inspecteur
        if (GUI.changed)
        {
            EditorUtility.SetDirty(gameEvent);
        }
    }
}

