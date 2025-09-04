using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GaussianUI : MonoBehaviour
{
    [SerializeField] private List<string> gaussianLabels;
    [SerializeField] private TextMeshProUGUI labelText;
    [SerializeField] private GameObject labelPanel;
    [SerializeField] private float labelDisplayDuration = 3.0f;

    private Coroutine hideLabelCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        GSChanger.Instance.OnGaussianChanged += ChangeGaussianLabel;
        
        // Initially hide the label panel
        if (labelPanel != null)
        {
            labelPanel.SetActive(false);
        }
    }

    void ChangeGaussianLabel(string newLabel)
    {
        if (labelText != null)
        {
            labelText.text = newLabel;
        }

        ShowLabelPanel();
    }

    void ShowLabelPanel()
    {
        if (labelPanel == null) return;

        // Show the label panel
        labelPanel.SetActive(true);

        // Stop any existing hide coroutine
        if (hideLabelCoroutine != null)
        {
            StopCoroutine(hideLabelCoroutine);
        }

        // Start new hide coroutine
        hideLabelCoroutine = StartCoroutine(HideLabelAfterDelay());
    }

    IEnumerator HideLabelAfterDelay()
    {
        yield return new WaitForSeconds(labelDisplayDuration);
        
        if (labelPanel != null)
        {
            labelPanel.SetActive(false);
        }
        
        hideLabelCoroutine = null;
    }

    void OnDestroy()
    {
        if (GSChanger.Instance != null)
        {
            GSChanger.Instance.OnGaussianChanged -= ChangeGaussianLabel;
        }
    }
}
