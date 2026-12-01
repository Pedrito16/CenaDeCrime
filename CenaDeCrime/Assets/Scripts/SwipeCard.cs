using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;
public class SwipeCard : MonoBehaviour
{
    [SerializeField] Transform cardTransform;
    [SerializeField] AudioSource flipSound;
    [SerializeField] float rotationTime = 0.5f;
    [SerializeField] float swipeThreshold = 10f;
    [SerializeField] Vector2 initialScrollPos;
    [SerializeField] Tween spinTween;
    void Start()
    {
        
    }
    public void OnSwipe(InputAction.CallbackContext context)
    {
        if (spinTween == null && context.started)
        {
            initialScrollPos = Input.mousePosition;
        }else if (spinTween == null && context.canceled)
        {
            Vector2 finalPos = Input.mousePosition;
            Vector2 swipeDelta = finalPos - initialScrollPos;
            if(Mathf.Abs(swipeDelta.x) >= swipeThreshold)
                HandleSwipe(swipeDelta);
        }
    }
    public void HandleSwipe(Vector2 swipeDelta)
    {
        flipSound.Play();
        if (swipeDelta.x > 0)
            spinTween = cardTransform.DORotate(new Vector3(0, cardTransform.rotation.eulerAngles.y - 180, 0), rotationTime).OnComplete(() => spinTween = null);
        else if (swipeDelta.x < 0)
            spinTween = cardTransform.DORotate(new Vector3(0, cardTransform.rotation.eulerAngles.y + 180, 0), rotationTime).OnComplete(() => spinTween = null);
    }
}
