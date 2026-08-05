using TMPro;
using UnityEngine;

public class WorkBoxUI : MonoBehaviour
{
    [Header("연결")]
    public WorkBoxProducer producer;

    [Header("UI")]
    public TMP_Text countText;

    void Update()
    {
        if (producer == null)
            return;

        if (countText == null)
            return;

        countText.text =
            producer.CurrentWorkBoxCount +
            " / " +
            producer.MaxWorkBox;
    }
}