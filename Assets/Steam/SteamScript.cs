using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;
using UnityEngine.SceneManagement;

public class SteamScript : MonoBehaviour
{
	protected Callback<GameOverlayActivated_t> m_GameOverlayActivated;

	Menu menu;

	bool overlayActive;

	//Test init steammanager
	void Start()
	{
		//Init menu
		if (SceneManager.GetActiveScene().name != "Menu")
			menu = GameObject.Find("MenuObjects").GetComponent<Menu>();

		if (SteamManager.Initialized)
		{
			string name = SteamFriends.GetPersonaName();
			Debug.Log(name);
		}

	}
	private void OnEnable()
	{
		if (SteamManager.Initialized)
		{
			m_GameOverlayActivated = Callback<GameOverlayActivated_t>.Create(OnGameOverlayActivated);
		}
	}

	private void OnGameOverlayActivated(GameOverlayActivated_t pCallback)
	{
		if (pCallback.m_bActive != 0)
		{
			Debug.Log("Steam Overlay has been activated");
			overlayActive = true;
		}
		else
		{
			Debug.Log("Steam Overlay has been closed");
			overlayActive = false;
		}
	}

    private void Update()
    {
		if (menu != null)
        {
			if (overlayActive)
				menu.OpenMenu();
		}		
    }
}
