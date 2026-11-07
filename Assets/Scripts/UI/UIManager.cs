using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("미션 UI 뼈대")]
    [SerializeField] GameObject missionPanel;
    [SerializeField] Image missionImage;
    [SerializeField] TextMeshProUGUI missionText;

    [Header("미션 고정위치 UI")]
    [SerializeField] GameObject Panel;
    [SerializeField] TextMeshProUGUI panelText;

    [Header("UI 코루틴 시간")]
    [SerializeField] float RoutineTime = 2f;

    [Header("미션 성공 실패 UI")]
    [SerializeField] GameObject passPanel;
    [SerializeField] TextMeshProUGUI passText;
    [SerializeField] GameObject failPanel;
    [SerializeField] TextMeshProUGUI failText;

    [Header("몬스터 촬영 진행 UI")]
    [SerializeField] PhotoCheck photoProgressUI;

    private Coroutine missionRoutine;
    private Coroutine resultRoutine;

    private void Awake()
    {
        if(Instance == null) Instance = this;
        missionPanel.SetActive(false);
        Panel.SetActive(false);

        passPanel.SetActive(false);
        failPanel.SetActive(false);
    }

    public void ShowUI(Sprite MissionImage , string MissionText)
    {
        if (missionRoutine != null)
            StopCoroutine(missionRoutine);

        missionImage.sprite = MissionImage;
        missionText.text = MissionText;

        panelText.text = MissionText;

        missionRoutine = StartCoroutine(ShowRoutine());
        //미션을 완료하거나 다음 미션으로 넘어가면 지금 미션을 다시 false로 바꾸는 방법 생각해보기
    }

    public void PassUI(string message, Action onFinished = null)
    {
        ShowResult(passPanel, passText, failPanel, message, onFinished);
    }

    public void FailUI(string message, Action onFinished = null)
    {
        ShowResult(failPanel, failText, passPanel, message, onFinished);
    }

    private void ShowResult(GameObject targetPanel, TextMeshProUGUI targetText, GameObject otherPanel,
        string message, Action onFinished)
    {
        if (resultRoutine != null)
            StopCoroutine(resultRoutine);

        targetText.text = message;

        otherPanel.SetActive(false);
        targetPanel.SetActive(true);

        resultRoutine = StartCoroutine(HideResultRoutine(targetPanel, onFinished));
    }

    private IEnumerator HideResultRoutine(
       GameObject targetPanel,
       Action onFinished)
    {
        yield return new WaitForSeconds(RoutineTime);

        targetPanel.SetActive(false);
        resultRoutine = null;

        onFinished?.Invoke();
    }

    IEnumerator ShowRoutine()
    {
        missionPanel.SetActive(true);
        Panel.SetActive(false );

        yield return new WaitForSeconds(RoutineTime);

        missionPanel.SetActive(false);
        Panel.SetActive(true);

        missionRoutine = null;
    }

    public void HideMissionUI()
    {
        if (missionRoutine != null)
        {
            StopCoroutine(missionRoutine);
            missionRoutine = null;
        }
        missionPanel.SetActive(false);
        Panel.SetActive(false);
    }

    public void ShowPhotoProgress(int requiredCount)
    {
        photoProgressUI.Show(requiredCount);
    }

    public void UpdatePhotoProgress(int successCount)
    {
        photoProgressUI.UpdateProgress(successCount);
    }

    public void HidePhotoProgress()
    {
        photoProgressUI.Hide();
    }
}
