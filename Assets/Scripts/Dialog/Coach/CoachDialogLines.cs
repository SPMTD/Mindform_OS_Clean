using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoachDialogLines : MonoBehaviour
{
    //Coaching texts
    public List<string> progressLines = new List<string>();
    public List<string> coachingLines = new List<string>();
    public List<string> encouragementLines = new List<string>();

    //Coaching Audioclips
    public List<AudioClip> progressAudioLines = new List<AudioClip>();
    public List<AudioClip> coachingAudioLines = new List<AudioClip>();
    public List<AudioClip> encouragementAudioLines = new List<AudioClip>();

    private void Start()
    {
        AddProgressLines();
        AddCoachingLines();
        AddEncouragementLines();
    }

    /// <summary>
    /// Periodically played Lines as the player moves through the levels.
    /// Used to give context to the area and the objectives
    /// </summary>
    private void AddProgressLines()
    {
        // ---------------------------------- START TUTORIAL ----------------------------------
        //Start tutorial
        progressLines.Add("Consider this the starting line of your journey. I, your ever-so-charming coach, am here to guide you through the labyrinthine corridors of your mind. So let’s climb, shall we?");
        /*progressLines.Add("Well, well, well, that was quite impressive!");
        progressLines.Add("You might find some grips a bit challenging, but there's a reason for that. It's all about learning and growing.");*/
        progressLines.Add("A gentle reminder: don't swing too hard, or your grip might slip away. It's an art of balance and precision");
        progressLines.Add("Great job getting here! You must feel good about it. I bet you can't wait to see what comes next!");
        progressLines.Add("Oops, you missed that one. How does it make you feel? A bit confused, or are you feeling frustrated? Remember, emotions can affect how well you perform.");

        // ---------------------------------- END TUTORIAL ----------------------------------

        // ---------------------------------- START NEUROASIS ----------------------------------

        //First time Neuroasis
        //TODO: Remove!
        /*progressLines.Add("Welcome to Neuroasis, the hottest spot in town – well, inside your noggin at least. " +
            "Each time you stumble and fall, just remember, it's not about how hard you fall, it's about how many new connections your brain makes when you get back up. " +
            "And boy, will those connections light up the sky like a Christmas tree! " +
            "Take that leap off the island of wishful thinking and climb towards your goals. " +
            "Don't wait for others to make it happen for you, make your own succes!");*/

        //Jumped off Neuroasis mountain
        /*progressLines.Add("Ah, the age-old dilemma: wishing for something versus making it happen." +
            " It's time to stop dreaming and start doing!" +
            " Take that leap off the island of wishful thinking and climb towards your goals." +
            " Don't wait for others to make it happen for you, make your own succes!");*/

        // ---------------------------------- END NEUROASIS ----------------------------------

        // ---------------------------------- START MINDFULSTAGE ----------------------------------

        //Start MindfulStage
        /*progressLines.Add("Alright, let's kick things off. " +
            "Remember how well you handled the tutorial? " +
            "I bet you can't wait to see what we have in store for you! " +
            "Quick thing: close your eyes for a second. What's your mood like now? " +
            "Feeling happy, excided I assume?");*/

        //Start MindfulStage first mindful area
        progressLines.Add("Imagine the 'H' key as a light in darkness. Give it a gentle tap, and voilà – it uncovers unseen routes");

        //Start MindfulStage tweede mindful area
        /*progressLines.Add("Great job so far, keep moving forward!");*/

        //End MindfulStage
        progressLines.Add("Great work! Now listen to the birds, see the peaceful green in your thoughts? " +
            "Pros aim for this: maintaining focus, staying relaxed, and being aware of how experiences and emotions influence their performance. " +
            "And this Low Gravity? It offers a Zen state, allowing you to focus on your journey.");

        /*progressLines.Add("Look at the landscapes. This is how peaceful your mind needs to be, with full focus on the immediate task: the climb.");*/

        progressLines.Add("Great work! You're staying focused and calm, letting your emotions and thoughts exist. " +
            "Now, as you enter a new stage, expect some tough spots. Your inner critic may try to disrupt you. Keep your focus, good luck!");
        
        /*progressLines.Add("Nice one! That was a fantastic jump. It must feel pretty good, doesn't it?");*/

        /*progressLines.Add("Boy, that was a fantastic jump! You're truly concentrating on your task there.");*/

        /*progressLines.Add("For great pros, the goal isn't to let emotions drive performance. It's to perform despite any emotions. That's what we're here to practice. It’s a skill to develop, and the best players have been in your shoes. Now, it’s your time.");*/

        progressLines.Add("Alright, gamer. Just be with your breathing. Notice your thoughts, then refocus on your breath. Namaste, my friend.");

        progressLines.Add("Keep in mind, thoughts are just that – thoughts. They're not who you are.");



        // ---------------------------------- END MINDFULSTAGE ----------------------------------

        // ---------------------------------- START VALUESTAGE ----------------------------------

        //Start walking to cage
        progressLines.Add("Coming up next: it's time to leave your comfort zone. It's meant to be challenging. Instead of just aiming to reach the top of the cage, consider ways you can grow.");

        //End of level
        /*progressLines.Add("You might say, 'Climbing isn't for me,' yet you climb. Makes you wonder, is that the real you, or just a passing thought?");

        progressLines.Add("Nicely done! That jump is a perfect example of focusing and aiming for the next hold");
        
        progressLines.Add("Stay alert, there's a big jump coming up. Ensure your focus is where it needs to be.");
        
        progressLines.Add("I'm somewhat hesitant about this next climb. A part of me really wants to leave it out. But, I'm pushing for courage and believe it's valuable for you, so let's take it on.");*/

        progressLines.Add("You're on the right track: observe what's happening, learn from it, enhance your skills, and become better.");

        progressLines.Add("Well, well, well, that was quite impressive!");

        // ---------------------------------- END VALUESTAGE ----------------------------------

        // ---------------------------------- START FINALSTAGE ----------------------------------

        //Player enters stadium
        progressLines.Add("Look at the cub in the grand stadium, the final stage. Take in the view. Remember, it's all about learning. By adding up these experiences, your chances of winning grow.");

        //Player on top of trophy
        progressLines.Add("When you're on the big stage, you don't act just because of a unique feeling – you act in spite of all the emotions that come your way,");

        //Player grabs trophy
        /*progressLines.Add("You've done a speedy warm-up. Just remember, be mindful not to knock your head.");

        progressLines.Add("Here’s a difficult part. See it as navigating a maze, and stay focused on seeking out the proper path.");*/

        progressLines.Add("Congratulations, champion! You made it, you've won, and it's all thanks to your commitment to learning and focusing on the process.");

        // ---------------------------------- END FINALSTAGE ----------------------------------       

        // ---------------------------------- BACK ON NEUROASIS ----------------------------------
        /*progressLines.Add("Well, well, well, look who made it to the top of the mountain! Congrats, champ! But don't get too comfy up there. Winning is just the beginning of the journey. " +
            "If you want to stay on top, you gotta keep growing like a plant that keeps reaching for the sun. " +
            "So, put on those climbing shoes and let's ascend that mountain once more! Who knows, maybe you'll find a hidden treasure or a cool ice cream truck on the way up.");

        // ---------------------------------- BACK ON NEUROASIS (SECOND TIME)----------------------------------
        progressLines.Add("Oh, so you've made it to the top, have you? Well, don't get too comfortable, champ. There's always someone ready to take you down a peg or two. " +
            "You gotta keep pushing, keep climbing, and keep evolving if you wanna stay on top. " +
            "It's like that old saying: \"The view from the summit is great, but the air is thin and there's no Wi-Fi.\" " +
            "So, stay hungry, stay focused, and keep your eyes on the prize.");*/
    }

    /// <summary>
    /// Coaching lines that have a chance of triggering after returning to the climb after a fall.
    /// </summary>
    private void AddCoachingLines()
    {
        coachingLines.Add("This journey has its challenging parts. It's all part of learning something new. " +
            "You've put in a good effort. I believe you're ready for this next step. Ready to go?");

        coachingLines.Add("What’s capturing your focus? Probably  emotions. But don’t forget what brought you here. " +
            "It wasn't emotion; it was your focus on climbing. Focus on the present challenge and think about the next hold!");

        coachingLines.Add("Notice this when you're calm and content within, that's when you can soar to incredible heights!");

        coachingLines.Add("Attention, in a way, is the money you use to purchase a great performance.");       

        coachingLines.Add("Hold on a moment. Where did your thoughts go? We can't afford to be trapped by too much analysis, can we? Let’s refocus our attention!");

        coachingLines.Add("Picture this game like you're in a shooter. The crosshair is where you're aiming. Try targeting the holds as if you're shooting them.");

        coachingLines.Add("Notice everything that's happening – your thoughts, feelings, emotions. But then, release these thoughts and feelings. " +
            "Next, decide what's most important and refocus on your plan for the game.");

        coachingLines.Add("The thought 'I can't make this climb' works like a pink elephant in your mind. " +
            "The more you think about it, the more stuck you get, affecting your focus and performance.");

        coachingLines.Add("To do your best, self-confidence isn't the main ingredient. " +
            "What you really need is the ability to do what needs to be done, whenever it’s needed.");

        coachingLines.Add("Being successful in sports means recognizing the chaos like a storm, " +
            "but still keeping your focus on the task and acting based on what's important to you then.");

        coachingLines.Add("Feeling frustrated? If yes, that’s great! It means you’re eager to grow and improve. " +
            "Every top athlete focuses on the immediate task – for you, it's the hold. " +
            "Let's think about how to overcome this. With your earlier determination, you're sure to find a way.");

        coachingLines.Add("Consider this quick thought: 'You can't really learn swimming by staying on dry ground.");

        coachingLines.Add("The true champion isn't the one who's mistake-free, " +
            "but the one who manages mistakes and difficult days successfully.");

        coachingLines.Add("Visualize seeing yourself sitting among the crowd, just after coming off the stage. " +
            "There, you meet your younger self. What words of wisdom would you offer?");

        coachingLines.Add("Emotions often surface when your key goals are at risk or close to being realized. " +
            "Feeling fear is a natural thing. The real issue isn't just feeling it, but how you handle and respond to it.");

        coachingLines.Add("Risk it, try, and even if you fail, it's okay. Better to do so here than when you're on the main stage.");

        /*coachingLines.Add("Oh, obstacles, failures, and losing games, what a fun playground for us to test ourselves and try new things! " +
            "And of course, we can't forget the good old setback, the perfect chance to show off our resilience and rise to the top! " +
            "So, let's embrace the challenges with open arms and show 'em who's boss!");

        coachingLines.Add("Ah, failure. The bitter taste of defeat. But don't you worry, my dear player. Failure is just another opportunity to learn and grow. " +
            "So, when it happens, take a deep breath, ask yourself the right questions, and move on. " +
            "Because in the end, it's not about winning or losing, it's about what you learn along the way. And if you're not learning, well, then you're just playing a really boring game.");

        coachingLines.Add("Ah, the world of sports! Where the talented roam free, and the mediocre settle in to blame the universe for their failures. " +
            "But let me ask you, dear player: Are you one of those who can’t handle a loss and just blames it on everything and everyone else?");

        coachingLines.Add("Anger! The emotion we all love to hate. But as your wise coach, I'm here to tell you that when used correctly, anger can be a powerful tool. " +
            "Just make sure to keep it under control, like a wild stallion you're trying to ride. So, next time you feel angry, don't punch a wall or scream into a pillow. " +
            "Use it to fuel your performance and become the champion you were always meant to be!");

        coachingLines.Add("Mental focus and concentration! The key to victory in this game, and perhaps even in life itself! " +
            "Forget about talent or skill, it's all about being able to stare at a screen for hours on end without getting distracted by your phone or a pesky fly. Can you do it?");*/
    }

    /// <summary>
    /// Encouragement lines played periodically through the levels
    /// </summary>
    private void AddEncouragementLines()
    {
        encouragementLines.Add("Congratulations! You're doing great! Just like a hamster on a wheel, keep running and don't stop. " +
            "You'll get there eventually, or at least get exhausted trying. But hey, it's the effort that counts, right?");

        encouragementLines.Add("Ah, the classic \"believe in yourself\" pep talk. " +
            "You know what they say, \"if you can dream it, you can achieve it!\" But let's be real, dreaming alone won't cut it. " +
            "You gotta put in the hard work and dedication, too. And maybe a little bit of luck. So, sure, believe in yourself, but also believe in the power of caffeine and a good night's sleep. " +
            "Trust me, it works wonders.");

        encouragementLines.Add("Oh, look at you, you're moving forward! How exciting! " +
            "You're like a train, chugging along, but without the need for coal or tracks or...okay, maybe not that much like a train, but you get the idea. Keep it up!");

        encouragementLines.Add("Ah, yes! Another day, another chance to make magic happen. " +
            "And you're doing just that! Keep it up, and who knows, you might just become a wizard.");

        encouragementLines.Add("Keep pushing, keep moving, keep climbing that mountain, and if you're lucky, you might just reach the top. " +
            "But don't be surprised if you find yourself at the bottom again!");

        encouragementLines.Add("Oh boy, oh boy, all that hard work and dedication is finally gonna pay off! " +
            "It's like investing in a stock and finally seeing it soar! Or like finally finding your keys after tearing your apartment apart. Keep on keeping on, buddy!");

        encouragementLines.Add("Ah, progress! You know what they say: every little bit counts, " +
            "unless you're walking backwards, then you're just undoing it all.");

        encouragementLines.Add("Ah, another moment where you're tempted to throw in the towel, huh? Well, let me tell you something: giving up is like getting stuck in quicksand - it sucks you down and never lets go. So, don't let it get the best of you! " +
            "Keep fighting, keep moving forward, and before you know it, you'll have escaped the clutches of that pesky quicksand and made it to the other side.");
    }
}
