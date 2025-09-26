using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DashManager : MonoBehaviour
{
    [SerializeField] private GameObject dash, dashBar;

    [SerializeField] private CharacterMovement mov;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        UpdateDashState();
    }

    public void UpdateDashCount(int dashCount) 
    {
        for (int i = dashBar.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(dashBar.transform.GetChild(i).gameObject);

        }


        for (int i = 0; i < dashCount; i++)
        {
            GameObject mDash = Instantiate(dash);
            mDash.transform.SetParent(dashBar.transform, false);

        }
    }

    public void UpdateDashState()
    {

        int dashTracker = 0;

        foreach (DashState dash in dashBar.GetComponentsInChildren<DashState>())
        {
            if (dashTracker >= mov.dashAmount)
            {
                dash.state = true;
            }

            else
            {
                dash.state = false;
            }

            dashTracker++;
            dash.RefreshDashState();
        }

        dashTracker = 0;
    }
}
