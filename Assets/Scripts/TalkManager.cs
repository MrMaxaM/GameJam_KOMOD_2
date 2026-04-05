using UnityEngine;
using System.Collections;

public class TalkManager : MonoBehaviour
{
    public static TalkManager Instance;
    public DialogueBubble bubble;

    // Статическая переменная живет всю сессию (до закрытия игры)
    private static bool tutorialShownThisSession = false;
    private bool isTutorialActive = false;
    private bool isFinalelActive = false;

    void Awake() => Instance = this;

    void Start()
    {
        if (!tutorialShownThisSession)
        {
            StartCoroutine(ShowTutorial());
        }
    }

    IEnumerator ShowTutorial()
    {
        isTutorialActive = true;
        tutorialShownThisSession = true;

        yield return new WaitForSeconds(1f);
        bubble.ShowText("Эй, где это мы? Надо бы поаккуратнее с этим корытом!");
        yield return new WaitForSeconds(4f);
        bubble.ShowText("Не растеряй запчасти по дороге, пешком мы отсюда не уйдём!");
        yield return new WaitForSeconds(4f);
        bubble.ShowText("Надо хорошенько разогнаться, может получится вернуться назад.");
        yield return new WaitForSeconds(4f);
        
        isTutorialActive = false;
    }

    public void ShowFinale()
    {
        isFinalelActive = true;
        bubble.ShowText("Ого, кажется получилось!!!");
    }

    public void SayComment(string comment, bool force = false)
    {
        // Если идет туториал — другие реплики не проходят
        if (isTutorialActive && !force || isFinalelActive && !force) return;
        
        bubble.ShowText(comment);
    }
}