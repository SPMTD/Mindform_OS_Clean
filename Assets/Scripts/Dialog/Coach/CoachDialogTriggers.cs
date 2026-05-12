using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoachDialogTriggers : MonoBehaviour
{
    //Scripts
    CoachDialog coachDialog;

    public bool triggerFallDialog;
    public bool triggerProgDialog;
    public bool triggerSpawnDialog;
    public bool triggerCoachNameUI;
    public bool isTriggering;

    /// <summary>
    /// TODO:
    /// Set up identifiers for different dialog triggers
    /// 1 : Falling -> when the player falls to ground / savepoint (only on certain falls)
    /// 2 : Falling -> when the players hands break free from any hold except flakes
    /// 3 : Height -> when the player reaches a certain point in the game
    /// 4 : Spawn -> when the player first spawns or comes back to the game
    /// </summary>

    // Start is called before the first frame update
    void Start()
    {
        coachDialog = GetComponent<CoachDialog>();
    }

    // Update is called once per frame
    void Update()
    {
        //Check wether a trigger is active and make sure another trigger is not busy
        if (triggerFallDialog && !isTriggering)
        {
            triggerFallDialog = false;
            isTriggering = true;

            coachDialog.TriggerNextFallDialog();
        }

        if (triggerProgDialog && !isTriggering)
        {
            triggerProgDialog = false;
            isTriggering = true;

            coachDialog.TriggerNextProgressionDialog();
        }

        if (triggerSpawnDialog && !isTriggering)
        {
            /*triggerSpawnDialog = false;*/
            isTriggering = true;

            coachDialog.TriggerNextSpawnDialog();
        }
    }
}
