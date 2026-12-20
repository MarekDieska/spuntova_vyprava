//AI generovane, ucel je len zahnutie textu v knihe pri loadingu nech to vyzera lepsie
using TMPro;
using UnityEngine;

[ExecuteAlways]
public class TextArc : MonoBehaviour
{
    [SerializeField] private float height = 25f;

    private void LateUpdate()
    {
        TMP_Text text = GetComponent<TMP_Text>();
        text.ForceMeshUpdate();

        TMP_TextInfo info = text.textInfo;
        Bounds bounds = text.textBounds;

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo character = info.characterInfo[i];
            if (!character.isVisible) continue;

            float x = (character.bottomLeft.x + character.topRight.x) / 2f;
            float t = (x - bounds.center.x) / bounds.extents.x;
            float lift = height * (1f - t * t);

            Vector3[] vertices = info.meshInfo[character.materialReferenceIndex].vertices;
            for (int v = character.vertexIndex; v < character.vertexIndex + 4; v++)
                vertices[v].y += lift;
        }

        text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }
}
