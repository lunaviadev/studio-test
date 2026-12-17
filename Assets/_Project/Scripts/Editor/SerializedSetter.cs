using UnityEditor;
using UnityEngine;

namespace Prototype.EditorTools
{
    internal sealed class SerializedSetter
    {
        private readonly SerializedObject so;

        public SerializedSetter(Object target) => so = new SerializedObject(target);

        public SerializedSetter Set(string path, float value) { Prop(path).floatValue = value; return this; }
        public SerializedSetter Set(string path, int value) { Prop(path).intValue = value; return this; }
        public SerializedSetter Set(string path, bool value) { Prop(path).boolValue = value; return this; }
        public SerializedSetter Set(string path, string value) { Prop(path).stringValue = value; return this; }
        public SerializedSetter Set(string path, Color value) { Prop(path).colorValue = value; return this; }
        public SerializedSetter Set(string path, Object value) { Prop(path).objectReferenceValue = value; return this; }
        public SerializedSetter SetEnum(string path, int index) { Prop(path).enumValueIndex = index; return this; }

        public SerializedSetter SetArray(string path, params Object[] values)
        {
            SerializedProperty p = Prop(path);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            return this;
        }

        public void Apply() => so.ApplyModifiedPropertiesWithoutUndo();

        private SerializedProperty Prop(string path)
        {
            SerializedProperty p = so.FindProperty(path);
            if (p == null)
                throw new System.ArgumentException($"No serialized property '{path}' on {so.targetObject.GetType().Name}");
            return p;
        }
    }
}
