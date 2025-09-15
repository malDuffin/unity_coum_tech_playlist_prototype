using UnityEngine;

public class CoumTech_UIManager : MonoBehaviour
{
    public GameObject goPopUpInfoPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(goPopUpInfoPanel == null)
        {
            goPopUpInfoPanel = GameObject.Find("CoumTech:PopUpInfoPanel");
        }

        HideInfoPanel();
    }

    public void ToggleInfoPanel()
    {
        if (!goPopUpInfoPanel) return;

        if(goPopUpInfoPanel.active)
        {
            HideInfoPanel();
        }
        else
        {
            ShowInfoPanel();
        }
    }

    public void HideInfoPanel()
    {
        if (!goPopUpInfoPanel) return;

        goPopUpInfoPanel.SetActive(false);
    }

    public void ShowInfoPanel()
    {
        if (!goPopUpInfoPanel) return;

        goPopUpInfoPanel.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
