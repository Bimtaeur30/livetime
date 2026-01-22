using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(EventSO))]
public class EventSOEditor : UnityEditor.Editor
{
    [SerializeField] private VisualTreeAsset editorView = default;

    public override VisualElement CreateInspectorGUI()
    {

        VisualElement root = new VisualElement();

        editorView.CloneTree(root);

        DropdownField dropdownField = root.Q<DropdownField>("ClassDropdownField");

        FillDropdownField(dropdownField);

        return root;
    }

    private void FillDropdownField(DropdownField dropdownField)
    {
        dropdownField.choices.Clear();

        Assembly mainAssembly = Assembly.GetAssembly(typeof(EventAbstract));

        List<Type> derivedTypes = mainAssembly.GetTypes().Where(type => type.IsClass && type.IsAbstract == false && type.IsSubclassOf(typeof(EventAbstract))).ToList();

        dropdownField.choices.AddRange(derivedTypes.Select(type => type.FullName));

        if (dropdownField.choices.Count > 0 && string.IsNullOrEmpty(dropdownField.value))
        {
            dropdownField.SetValueWithoutNotify(derivedTypes[0].FullName);
        }
    }
}
