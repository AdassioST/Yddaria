using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WobblyText : MonoBehaviour
{
    public TMP_Text textComponent;

    [SerializeField] private float waveSpeed = 0.5f, waveLength = 0.4f, waveStrenght = 0.2f, fadeAmplitude = 1f;

    [SerializeField] private int maxOpacity = 255, minOpacity = 153;

    [SerializeField] private TextTrigger trigger;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        textComponent.ForceMeshUpdate();

        var textInfo = textComponent.textInfo;

        for (int i = 0; i < textInfo.characterCount; ++i)
        {
            var charInfo = textInfo.characterInfo[i];

            if (!charInfo.isVisible || !trigger.isVisible)
            {
                continue;
            }

            int matIndex = charInfo.materialReferenceIndex;

            var verts = textInfo.meshInfo[matIndex];

            Color32[] verColor = verts.colors32;
            var verPos = verts.vertices;

            for (int j = 0; j < 4; ++j)
            {
                var orig = verPos[charInfo.vertexIndex + j];

                verPos[charInfo.vertexIndex + j] = orig + new Vector3(0, Mathf.Sin(Time.time * waveSpeed + orig.x * waveStrenght) * waveLength, 0);

                int opacity = Mathf.RoundToInt(Mathf.Sin(Time.time * waveSpeed * 2 + orig.x * waveStrenght * fadeAmplitude * -1) * maxOpacity);

                byte alpha = (byte)Mathf.Clamp(opacity, minOpacity, maxOpacity);

                verColor[charInfo.vertexIndex + j].a = alpha;

            }
        }
        
        for (int i = 0; i < textInfo.meshInfo.Length; ++i)
        {
            var meshInfo = textInfo.meshInfo[i];
            meshInfo.mesh.vertices = meshInfo.vertices;

            var colorInfo = textInfo.meshInfo[i];
            colorInfo.mesh.colors32 = colorInfo.colors32;

            textComponent.UpdateGeometry(meshInfo.mesh, i);

        }
    }
}
