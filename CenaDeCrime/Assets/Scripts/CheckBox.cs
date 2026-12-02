using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class CheckBox : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    [SerializeField] Image boxImage;
    [SerializeField] Sprite emptyBox;
    [SerializeField] Sprite checkedBox;
    [SerializeField] UnityEvent onChecked;
    [SerializeField] CheckBoxChecker checkBoxChecker;
    [Space(10)]
    public bool isChecked = false;
    void Start()
    {
        checkBoxChecker = GetComponentInParent<CheckBoxChecker>();
        GameManager gameManager = GameManager.instance;
        if (gameManager.checkBoxVerifier != null)
            onChecked.AddListener(() => gameManager.checkBoxVerifier.CheckIfAnsweredAll());
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        isChecked = !isChecked;
        onChecked?.Invoke();
        checkBoxChecker.CheckForMarkedCheckBoxes(this);
        boxImage.sprite = isChecked ? checkedBox : emptyBox;
    }
    public void UnCheck()
    {
        isChecked = false;
        boxImage.sprite = emptyBox;
    }
}
