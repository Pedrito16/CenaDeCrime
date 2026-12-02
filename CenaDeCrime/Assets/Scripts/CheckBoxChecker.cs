    using UnityEngine;

public class CheckBoxChecker : MonoBehaviour
{
    [SerializeField] bool isChecked = false;
    [SerializeField] CheckBox[] checkBoxes;
    CheckBox firstCheckBoxChecked;
    public void CheckForMarkedCheckBoxes(CheckBox checkBoxClicked)
    {
        bool isBothChecked = true;
        for(int i = 0; i < checkBoxes.Length; i++)
        {
            if (!checkBoxes[i].isChecked)
            {
                isBothChecked = false;
                break;
            }
        }

        if(firstCheckBoxChecked != checkBoxClicked && isBothChecked)
            firstCheckBoxChecked.UnCheck(); // Uncheck the first checkbox if both are checked and the clicked checkbox is not the first one

        firstCheckBoxChecked = checkBoxClicked;
    }
    public bool AnsweredCheckBox()
    {
        for(int i = 0; i < checkBoxes.Length; i++)
        {
            if (checkBoxes[i].isChecked)
            {
                isChecked = true;
                print("estou checado: " + checkBoxes[i].name);
                return true;
            }
        }
        isChecked = false;
        return false;
    }
}
