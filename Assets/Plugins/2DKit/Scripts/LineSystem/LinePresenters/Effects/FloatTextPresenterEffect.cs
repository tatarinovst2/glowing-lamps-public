using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Kit.Lines
{
    [CreateAssetMenu(menuName = "Kit/Lines/Effects/Float")]
    public class FloatTextPresenterEffect : TextPresenterEffect
    {
        public override void UpdateEffect(TextPresenterEffectSpan textPresenterEffectSpan, TMP_Text textComponent,
            Vector3[] originalVertices)
        {
            TMP_TextInfo textInfo = textComponent.textInfo;
            TMP_CharacterInfo[] charInfos = textInfo.characterInfo;
            TMP_MeshInfo[] meshInfos = textInfo.meshInfo;

            // Get a time-based value for consistent animation across characters
            float time = Time.timeSinceLevelLoad;
            float effectValue = textPresenterEffectSpan.GetValue<float>();
            int startIndex = textPresenterEffectSpan.StartIndex;
            int endIndex = textPresenterEffectSpan.EndIndex;

            HashSet<int> dirtyMaterialIndices = new HashSet<int>();

            for (int i = startIndex; i < endIndex; i++)
            {
                if (i >= textInfo.characterCount || charInfos[i].isVisible == false)
                {
                    continue;
                }

                TMP_CharacterInfo charInfo = charInfos[i];
                int materialIndex = charInfo.materialReferenceIndex;
                int vertexIndex = charInfo.vertexIndex;
                Vector3[] verts = meshInfos[materialIndex].vertices;

                // Calculate unique offset for each character based on its index and the time
                float charOffset = Mathf.Sin(time * effectValue + i) * effectValue;

                if (textComponent is TextMeshPro)
                {
                    charOffset = Mathf.Sin(time * 10f + i) * effectValue;
                }

                Vector3 offset = new Vector3(charOffset, charOffset, 0f);

                // Apply the unique offset to each character using original position
                verts[vertexIndex + 0] = originalVertices[vertexIndex + 0] + offset;
                verts[vertexIndex + 1] = originalVertices[vertexIndex + 1] + offset;
                verts[vertexIndex + 2] = originalVertices[vertexIndex + 2] + offset;
                verts[vertexIndex + 3] = originalVertices[vertexIndex + 3] + offset;

                dirtyMaterialIndices.Add(materialIndex);
            }

            foreach (int matIndex in dirtyMaterialIndices)
            {
                TMP_MeshInfo info = meshInfos[matIndex];
                info.mesh.vertices = info.vertices;
            }

            textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        }
    }
}
