using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ReticleSetter : MonoBehaviour
{
    [SerializeField] RawImage activeReticleRawImage;
    [SerializeField] RectTransform imageRectTransform;
    [SerializeField] Texture iceReticle;
    [SerializeField] Texture fireReticle;
    [SerializeField] Texture windReticle;
    [SerializeField] CharacterControllerFPS characterControllerFPSref;

    void Update()
    {
        EnsureFPSRef();
        SetReticle();
    }

    private void SetReticle()
    {
        switch (characterControllerFPSref.activeWand.name)
        {
            case "IceWand":
                activeReticleRawImage.texture = iceReticle;
                imageRectTransform.sizeDelta = new Vector2(20, 20);
                break;
            case "FireWand":
                activeReticleRawImage.texture = fireReticle;
                imageRectTransform.sizeDelta = new Vector2(100, 100);
                break;
            case "WindWand":
                activeReticleRawImage.texture = windReticle;
                imageRectTransform.sizeDelta = new Vector2(60, 60);
                break;
            default:
                break;
        }
    }

    private void EnsureFPSRef()
    {
        if (characterControllerFPSref != null)
            return;

        var playerRef = GameObject.FindGameObjectWithTag("Player").GetComponent<CharacterControllerFPS>();
        if (playerRef != null)
        {
            characterControllerFPSref = playerRef;
            return;
        }
    }
}
