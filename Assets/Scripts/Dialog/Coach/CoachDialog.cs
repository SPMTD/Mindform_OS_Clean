using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Audio;

public class CoachDialog : MonoBehaviour
{


    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>



    string[] coachLines = new string[] {"I will be your support and guide towards becoming the legend you dreamed of being.",
                                        "For the duration of the game I will help by giving some insight to what you are feeling.", "Are you ready to go?", "This will be quite the unforgiving journey.", 
                                        "It will be hard and tough, but it's also going to be great!"};

    public List<string> coachSpawnLines = new List<string>();
    public List<string> tooLongSpawnLines = new List<string>();
    public List<string> coachFallLines = new List<string>();
    public List<string> coachProgressionLines = new List<string>();
    
    /*public string[] coachProgressionLines = new string[] { "Yes, you did it! You can be very proud of this achievement. Look at the sky above you, your growth mindset neurons are growing like crazy right now!", "Good job, that’s it. Keep going like that!" };*/
    /*public string[] coachSpawnLines = new string[] { "Welcome, to the journey towards your dream goal!", ""};*/

    [SerializeField]
    AudioClip[] coachLinesAudio = new AudioClip[] { };
    [SerializeField]
    AudioClip[] coachFallLinesAudio = new AudioClip[] { };
    [SerializeField]
    AudioClip[] coachProgressionLinesAudio = new AudioClip[] { };
    [SerializeField]
    AudioClip[] coachSpawnLinesAudio = new AudioClip[] { };

    public GameObject dialogManagerObject;
    public GameObject coachDialogObject;        
    public DialogManager dialogManager;
    public CoachDialogTriggers coachDialogTriggers;
    public CoachNameByPlayer coachNameByPlayer;
    public TMP_Text coachDialogText;
    public AudioSource dialogAudioSource;
    public AudioMixerGroup audioMixerGroup;

    int index;
    int fallIndex = 0;
    int progIndex = 0;
    int spawnIndex = 0;

    public bool dialogActive = false;
    public bool namedCoach = false;

    // Start is called before the first frame update
    void Start()
    {
        //Initiate dialog manager
        dialogManagerObject = GameObject.Find("Dialog");
        dialogManager = dialogManagerObject.GetComponent<DialogManager>();

        coachNameByPlayer = dialogManagerObject.GetComponentInChildren<CoachNameByPlayer>();
        coachDialogTriggers = dialogManagerObject.GetComponentInChildren<CoachDialogTriggers>();

        //Initiate text objects
        coachDialogObject = GameObject.Find("CoachDialogText");
        coachDialogText = coachDialogObject.GetComponent<TMP_Text>();

        //Initiate audio source
        dialogAudioSource = GetComponent<AudioSource>();
        /*dialogAudioSource.outputAudioMixerGroup = audioMixerGroup;*/

        /*SetupCoachDialog();*/

        /*AddCoachInitialSpawnLines();
        AddCoachFallLines();*/

        //Check for playerprefs
        /*if (PlayerPrefs.HasKey("coachLinesSpawnIndex"))
        {
            spawnIndex = PlayerPrefs.GetInt("coachLinesSpawnIndex");
            progIndex = PlayerPrefs.GetInt("coachLinesProgressionIndex");
            fallIndex = PlayerPrefs.GetInt("coachLinesFallIndex");
        }*/

        spawnIndex = UserSession.coachLinesSpawnIndex;
        progIndex = UserSession.coachLinesProgressionIndex;
        fallIndex = UserSession.coachLinesFallIndex;
    }

    private void Update()
    {
        /*if (namedCoach && !dialogManager.playingAudio && coachDialogTriggers.triggerCoachNameUI)
        {
            coachNameByPlayer.enabled = true;
            coachNameByPlayer.isActive = true;
            coachNameByPlayer.coachNamePanel.active = true;
        }
        else
        {
            coachNameByPlayer.isActive = false;
            coachNameByPlayer.coachNamePanel.active = false;
            coachNameByPlayer.enabled = false;
        }
*/
        if (!dialogManager.playingAudio)
        {
            coachDialogTriggers.isTriggering = false;
        }

/*        Debug.Log(spawnIndex);*/

        /*if (spawnIndex == 2 && !dialogManager.writing && !namedCoach)
        {
            Invoke(nameof(TriggerNextSpawnDialog), 1f);
        }*/
    }

    //Setup the coach dialog
    public void SetupCoachDialog()
    {
        //Store current string in temps
        string tempString = coachSpawnLines[spawnIndex];
        AudioClip tempAudio = coachSpawnLinesAudio[spawnIndex];

        //Set index up for next line
        spawnIndex += 1;

        dialogManager.ReproduceText(tempString, coachDialogText);
        dialogManager.PlayAudio(dialogAudioSource, tempAudio);

        namedCoach = true;
    }

    //On trigger setup next dialog
    public void TriggerNextFallDialog()
    {               
        Debug.Log(fallIndex);
        Debug.Log(coachFallLines.Count);

        //Store current string in temps
        string tempString = coachFallLines[fallIndex];
        AudioClip tempAudio = coachFallLinesAudio[fallIndex];

        //Update index
        fallIndex += 1;

        //Update UserSession
        UserSession.coachLinesFallIndex = fallIndex;

        //Send to dialog manager
        dialogManager.ReproduceText(tempString, coachDialogText);
        dialogManager.PlayAudio(dialogAudioSource, tempAudio);
    }

    //On trigger setup next dialog
    public void TriggerNextProgressionDialog()
    {
        //Store current string in temps
        string tempString = coachProgressionLines[progIndex];
        AudioClip tempAudio = coachProgressionLinesAudio[progIndex];

        //Update index
        progIndex += 1;

        //Update UserSession
        UserSession.coachLinesProgressionIndex = progIndex;

        //Send to dialog manager
        dialogManager.ReproduceText(tempString, coachDialogText);
        dialogManager.PlayAudio(dialogAudioSource, tempAudio);
    }

    //On trigger setup next dialog
    public void TriggerNextSpawnDialog()
    {
        Debug.Log("Triggering next spawn dialog");

        if (spawnIndex >= coachSpawnLines.Count)
        {
            //Store current strings in temps
            List<string> tempList = tooLongSpawnLines;
            AudioClip tempAudio = coachSpawnLinesAudio[spawnIndex];

            //Update index
            spawnIndex += 1;

            //Update UserSession
            UserSession.coachLinesSpawnIndex = spawnIndex;

            //Send to dialog manager
            dialogManager.ReproduceMultipleSentences(tempList, coachDialogText);
            dialogManager.PlayAudio(dialogAudioSource, tempAudio);
        }
        else 
        {
            //Store current string in temps
            string tempString = coachSpawnLines[spawnIndex];
            AudioClip tempAudio = coachSpawnLinesAudio[spawnIndex];

            //Update index
            spawnIndex += 1;

            //Update UserSession
            UserSession.coachLinesSpawnIndex = spawnIndex;

            //Send to dialog manager
            dialogManager.ReproduceText(tempString, coachDialogText);
            dialogManager.PlayAudio(dialogAudioSource, tempAudio);
        }        

        if (spawnIndex <= 1)
            namedCoach = true;
    }

    /// <summary>
    /// ----------- LINES ------------
    /// </summary>
    
    void AddCoachInitialSpawnLines()
    {
        coachSpawnLines.Add("Welcome, to the journey towards your dream goal!");       
        
    }

    public void AddCoachSpawnLines()
    {
        coachSpawnLines.Add("My name is " + coachNameByPlayer.coachName + ", and i am your inner coach.");
        coachSpawnLines.Add("I will be your guide to becoming the legend you have always dreamt of being. Whilst you are playing the game I will periodically give you comments and feedback. I always set my expectations very high, but don’t worry because I know you will be able to reach them.");

/*        tooLongSpawnLines.Add("Are you ready? Because this is going to be quite an unforgiving journey.");
        tooLongSpawnLines.Add("It’s going to be hard and tough, but it’s also going to be an amazing adventure.");
        tooLongSpawnLines.Add("This is because we are going to work not only on your skills but more importantly on your mindset and goals! This will give you the tools to become a legend in your sport.");
        tooLongSpawnLines.Add("Furthermore, we are going to be reaching your goals by climbing this metaphorical (Though quite also physical as you can see) mountain. The same type you will have to face in real life to get to the top of your game.");
        tooLongSpawnLines.Add("In the coming weeks you will make a lot of mistakes, you will mess up at some point, every player does. This is on purpose. The road to success is not easy by any means otherwise everyone would be the greatest at what they do.");*/
        /*coachSpawnLines.Add("Are you ready? Because this is going to be quite an unforgiving journey. It’s going to be hard and tough, but it’s also going to be an amazing adventure. This is because we are going to work not only on your skills but more importantly on your mindset and goals! This will give you the tools to become a legend in your sport. Furthermore, we are going to be reaching your goals by climbing this metaphorical (Though quite also physical as you can see) mountain. The same type you will have to face in real life to get to the top of your game. In the coming weeks you will make a lot of mistakes, you will mess up at some point, every player does. This is on purpose. The road to success is not easy by any means otherwise everyone would be the greatest at what they do.");*/
    }

    void AddCoachProgressionLines()
    {

    }

    void AddCoachFallLines()
    {
        coachFallLines.Add("Oof, that must hurt.");
        coachFallLines.Add("This game is about creating an environment fit for learning.");        
        coachFallLines.Add("Failing is a crucial step to success.");
        coachFallLines.Add("Auch, but you’ll be okay. Let’s try this again.");
        coachFallLines.Add("What did I learn from this experience?");

        coachFallLines.Add("Each time you fall or make a mistake in some other game, you’ll learn something. Each failure gives you to opportunity to develop your strength, wisdom and challenge your perspective.");
        coachFallLines.Add("To dedicate yourself to developing your mindset for self-improvement.");
        coachFallLines.Add("Whenever you learn new things in this game, or new ways to push yourself, these tiny connections in the brain actually multiply and get stronger. You can look it up yourself by searching “Neuron growth”. The more that you challenge yourself, the more you’ll also learn to challenge the mind to learn, which causes those neuron connections to grow!");
        coachFallLines.Add("In a fixed mindset everything is about the outcome, with the focus on winning. A growth mindset allows you to value what you are doing regardless of outcome.");        
        coachFallLines.Add("There have been countless guides telling people about achieving success, but no one teaches us how to overcome failure, how to face and think about obstacles, how to deal and triumph over them, and so we are stuck.");
        coachFallLines.Add("Bad things happen, all you can do is accept it. Learn from the mistake and own it. Keep on going and don’t stop. This applies not only in this game environment, but also every other game and real-life sport aswell.");
        coachFallLines.Add("When failure does come, ask yourself: What did I do wrong here? What can I improve? What am I missing? This is by far the most important lesson you can teach yourself.");
        coachFallLines.Add("The brain is a muscle like any other active tissue. It can be built up and toned through the right exercises. Over time, your muscle memory grows to the point it intuitively responds to every familiar situation. Especially with failures, like in this game, or in others.");
        coachFallLines.Add("It’s ultimately your mental focus and concentration that determines whether you succeed or fail in this game, or any other for that matter.");
        coachFallLines.Add("Anyone can start this game. Few will be able to finish. But I just know you are going to do it, and by the end, you will have the tools to deal with whatever challenge comes your way on the road to the top! I am not going to let you fail!");
        coachFallLines.Add("If there is something you really want, then it’s probably something you will have to work pretty hard for. Success doesn’t come automatically, not here, not in life.");        
        coachFallLines.Add("Every failure is an instruction to yourself on what you should improve for the next time, it’s all about this realization. Especially after a making a mistake or losing a game.");
        coachFallLines.Add("With every obstacle you face, loss you endure, or mistake you make there is an opportunity to improve your mindset.");
        coachFallLines.Add("The world of sports is full of incredibly talented people who never succeed at anything. They show up, do what their supposed to do, and if it doesn’t work out, blame everything but themselves. Are you that kind of person?");
        coachFallLines.Add("You can’t just give up now! Keep Going!");
        coachFallLines.Add("Notice and feel all the emotions like anger and frustration after making a mistake or losing a game. Now put those emotions in a growth mindset perspective. Look honestly at your role in the mistake / loss, try to realize that it doesn’t define you or your talent. Instead ask yourself, What did I learn from this experience? How can I use it as a basis for growth");
        coachFallLines.Add("If you are not willing to put in the hard work and commitment, you might aswell just press ALT + F4, it’s that easy.");
        coachFallLines.Add("Most people get scared due to a fear of failure. They think it will inhibit their performance. But if you’re actually honest with yourself, you can actually use it as a very good motivator.");
        coachFallLines.Add("Now let’s go and try even a little harder this time.");
        coachFallLines.Add("Whatever obstacle you face, for example losing the game due to your mistake, you have a choice; Give up, or advance through and go beyond.");
        coachFallLines.Add("Let failure be a motivater, let it make you work harder that ever before. Use it, don’t run from it. So what if it makes you uncomfortable? Change always is. And the payoff is more than worth it");
        coachFallLines.Add("I will just give you a few phrases or ideas, that’s it. It is for you to figure out what to do with them and how to use them.");
        coachFallLines.Add("Obstacles, failures, the games that we lost are actually opportunities to test ourselves. To try new things, accept setbacks and, ultimately, to triump.");
        coachFallLines.Add("No one wins a match sitting on the couch with a book. Learn about yourself, and then trust what you know so you can take the next step in the process.");
        coachFallLines.Add("Instead of giving in to frustration, you can also put it to good use. It can power you actions, which, unlike our disposition, can become stronger and stronger.");
        coachFallLines.Add("Skills and achievements in this game or in your favorite game are gained through commitment and effort.");
        coachFallLines.Add("Passion and drive are completely worthless until those thoughts and dreams are converted into action.");
    }
}
