using UnityEngine;
using DG.Tweening;
public class FadeButton : MonoBehaviour
{
    [SerializeField] CanvasGroup buttonCanvasGroup;
    [SerializeField] float fadeTime = 0.5f;
    void Start()
    {
        
    }
    public void StartFadeIn()
    {
        buttonCanvasGroup.interactable = false;
        buttonCanvasGroup.DOFade(1, fadeTime).OnComplete(() => buttonCanvasGroup.interactable = true);
    }
    public void StartFadeOut()
    {
        buttonCanvasGroup.interactable = false;
        buttonCanvasGroup.DOFade(0, fadeTime / 2);
    }
}
