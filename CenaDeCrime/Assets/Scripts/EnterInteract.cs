using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class EnterInteract : Interactable
{
    [SerializeField] private string sceneName;
    [SerializeField] float delayTime = 1f;
    [SerializeField] AudioSource enterSound;
    [SerializeField] private Vector3 playerPosOnNewScene;
    protected override void Start()
    {
        base.Start();
    }
    public override void Interact()
    {
        gameManager.interactUI.SetTextAtive(false);
        enterSound.Play();
        StartCoroutine(OneSecond());
    }
    IEnumerator OneSecond()
    {
        yield return new WaitForSeconds(delayTime);
        SceneManager.LoadScene(sceneName);

    }
    public override void OnRaycastEnter()
    {
        base.OnRaycastEnter();
    }
    public override void OnRaycastExit()
    {
        base.OnRaycastExit();
    }
}
