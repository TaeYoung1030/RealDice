using UnityEngine;

public class PhotoCheck : MonoBehaviour
{
    [SerializeField] GameObject[] checkMarks;

    public void Show(int requiredCount)
    {
        gameObject.SetActive(true);

        for (int i = 0; i < checkMarks.Length; i++)
        {
            checkMarks[i].SetActive(false);

            // ¿ä±¸ È½¼öº¸´Ù ¸¹Àº ½½·ÔÀº ¼û±é´Ï´Ù.
            checkMarks[i].transform.parent.gameObject
                .SetActive(i < requiredCount);
        }
    }

    public void UpdateProgress(int successCount)
    {
        for (int i = 0; i < checkMarks.Length; i++)
        {
            checkMarks[i].SetActive(i < successCount);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
