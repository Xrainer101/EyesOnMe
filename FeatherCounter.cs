using TMPro;
using UnityEngine;

public class FeatherCounter : MonoBehaviour
{
    public static int featherCount = 0;
    [SerializeField] public TMP_Text featherText;

    private void Start()
    {
        GameManager.OnReset += resetFeathers;
    }

    public static bool changeFeatherCount(int feathers)
    {
        if(featherCount + feathers < 0)
        {
            return false;
        }
        featherCount += feathers;
        return true;
    }

    private void resetFeathers()
    {
        featherCount = 0;
    }

    private void Update()
    {
        featherText.text = featherCount.ToString();
    }
}
