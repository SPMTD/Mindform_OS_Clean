using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDialogLines : MonoBehaviour
{
    //enemy texts
    public List<string> enemyLines = new List<string>();

    //enemy Audioclips
    public List<AudioClip> enemyAudioLines = new List<AudioClip>();

    // Start is called before the first frame update
    void Start()
    {
        AddEnemyLines();
    }

    private void AddEnemyLines()
    {

        //New
        enemyLines.Add("Missed that, did you? But how? Oh, right, introductions are in order: I am the voice from your subconscious, the one you hear in moments of intense emotion.");
        enemyLines.Add("Sure, the idea of letting emotions go and having them carried away by the wind is great in theory, but it's much harder in practice!.");
        enemyLines.Add("Hey there, voice of doubt speaking! Curious question: why do you keep playing this game?.");
        enemyLines.Add("It’s as if you’re a hamster on a wheel, always running, never pausing. Like a journey that goes on forever without any destination.");
        enemyLines.Add("I have a question for you, dear player: Do you find yourself unable to accept defeat and end up blaming everything and everyone else?.");
        enemyLines.Add("Hello once more. Despite your hard work, I seem to be hindering your way to victory! This can make you think you should be doing better, leaving you frustrated and possibly ready to give up.");
        enemyLines.Add("The thought 'I can't make this climb' works like a pink elephant in your mind. The more you think about it, the more stuck you get, affecting your focus and performance.");
        enemyLines.Add("Progress is the goal, but in my thoughts, it's just about getting to the end, winning, and collecting accomplishments.");
        enemyLines.Add("Okay, I've realized progress matters, but then, what if I don't win? No way, that's not happening. Winning is essential. What would they think of me if I lost?");
        enemyLines.Add("What makes me think that the final result is the only important thing? That it's solely about winning?");
        enemyLines.Add("The aim is to observe, learn, improve, and grow as an athlete, yet it often feels more like: Win, win, and keep winning. Show your worth. As if everything is riding on it.");
        enemyLines.Add("Imagine if we start focusing on potential problems, rethinking our decisions, and valuing others' opinions over our own judgment.");

        //OLD
        /*enemyLines.Add("Oh, you have such high aspirations! How cute. ");

        enemyLines.Add("The chances of you achieving anything remotely close to success are slim to none.");

        enemyLines.Add("You might as well just settle for mediocrity and save yourself the disappointment.");

        enemyLines.Add("Ah, the ol' Alt F4 trick. Classic move. Just like that, all your problems are solved. ");

        enemyLines.Add("Just give up and move on to something easier.");

        enemyLines.Add("Oh, look who it is. Mr. Excuses himself.");

        enemyLines.Add("Can't take responsibility for your own mistakes, can you?");

        enemyLines.Add("Blame the universe if you have to. It's not like you're ever going to change.");

        enemyLines.Add("Why listen to the coach?");

        enemyLines.Add("And who needs hard work when you've got raw skill, right? It's not like practice makes perfect or anything.");

        enemyLines.Add("Mindfulness, the latest fad in self-help.");

        enemyLines.Add("Don't you just love the smell of mediocrity in the air?");

        enemyLines.Add("Why bother exploring new places or taking risks when you can just stay here in your cozy little bubble?");

        enemyLines.Add("Don't bother pushing yourself out of your comfort zone, it's not like anything better is out there.");

        enemyLines.Add("Why bother taking responsibility for your mistakes when you can just play the blame game?");

        enemyLines.Add("It's not like anyone actually expects you to succeed. Just stay in your cozy little comfort zone where failure isn't an option.");

        enemyLines.Add("Oh boy, can you imagine the gossip and ridicule you'll face if you don't succeed?");

        enemyLines.Add("Why bother reaching your full potential? You'll just make everyone else look bad.");

        enemyLines.Add("Better to stay mediocre and not make anyone feel inferior, right?");

        enemyLines.Add("Come on now. Don't be so hard on yourself. You're not good enough to handle this? ");

        enemyLines.Add("Look who we have here, the master of excuses.");

        enemyLines.Add("Can't blame your skills anymore, so you're blaming your equipment now? Classic move.");

        enemyLines.Add("Thinking that a Mindform can turn you into a legend. Adorable.");

        enemyLines.Add("Ah, my specialty: making mistakes. I'm the Picasso of failures.");

        enemyLines.Add("Yes, others are indeed better. Give them the medals.");

        enemyLines.Add("I should receive a trophy for my grandiose failures.");

        enemyLines.Add("Control? Oh, who has control over their life? I'll just let the winds of fate blow me wherever they please.");

        enemyLines.Add("I have a PhD in overthinking. It's like a mental marathon I run every day.");

        enemyLines.Add("If mistakes were currency, I'd be the richest person alive. Oh, the wealth of my blunders!");

        enemyLines.Add("I'm the master of self-sabotage, always finding creative ways to trip over my own feet.");

        enemyLines.Add("If mediocrity were a sport, I'd be the reigning champion. I have the trophies of averageness to prove it.");

        enemyLines.Add("I'm like a magnet for Murphy's Law. Whatever can go wrong, will go wrong, especially in my presence.");

        enemyLines.Add("If confidence were an outfit, I'd be forever stuck in mismatched socks and ill-fitting shoes.");

        enemyLines.Add("Opportunities knock on everyone's door, but I seem to have installed a 'Do Not Disturb' sign.");

        enemyLines.Add("My comfort zone is like quicksand—it lures me in, and the more I struggle, the deeper I sink.");

        enemyLines.Add("I have a black belt in second-guessing. I can doubt myself with the precision of a Zen master.");

        enemyLines.Add("Life's challenges are like puzzles, and I'm the person who keeps losing vital pieces.");

        enemyLines.Add("If luck were a lottery, I'd always hold the winning ticket... to disappointment.");

        enemyLines.Add("I'm a living contradiction, caught between the desire for change and the fear of leaving my comfort zone.");

        enemyLines.Add("The glass isn't half empty or half full; it's just shattered, and I'm left with the shards of broken expectations.");

        enemyLines.Add("I'm like a magnet for improbable outcomes. Probability bends its rules just to mess with me.");
        
        enemyLines.Add("I'm the conductor of the orchestra of self-doubt, playing a symphony of uncertainty.");

        enemyLines.Add("If life were a novel, I'd be the comic relief character, destined to stumble through misadventures.");

        enemyLines.Add("I have a knack for finding detours on the road to success. It's a scenic route of detours and U-turns.");

        enemyLines.Add("I'm the Picasso of self-sabotage, creating masterpieces of missed opportunities.");

        enemyLines.Add("Confidence? Oh, that's just a mythical creature that eludes me like a unicorn in the forest of self-doubt.");

        enemyLines.Add("If life were a board game, I'd always land on the 'Go directly to Failure' space.");

        enemyLines.Add("I'm like a human Murphy's Law, bringing chaos and mishaps wherever I go.");

        enemyLines.Add("My talent for procrastination is Olympic-level. I should win gold for my ability to delay everything.");

        enemyLines.Add("If confidence were a superpower, mine would be the ability to disappear in a cloud of self-doubt.");

        enemyLines.Add("My reflexes are as slow as a laggy connection, forever doomed to be outpaced and outplayed.");

        enemyLines.Add("I am the king of mistimed moves and catastrophic button mashes, a living glitch in the gaming matrix.");

        enemyLines.Add("Every defeat feels like a never-ending respawn cycle, trapped in an endless loop of disappointment.");

        enemyLines.Add("My gaming skills are a tragicomedy, where I stumble through the virtual realm like a bumbling NPC.");

        enemyLines.Add("I am like a character without an AI, lost in the algorithmic chaos of defeat and frustration.");

        enemyLines.Add("My gameplay is a cacophony of failure, with each decision echoing like a digital discord.");

        enemyLines.Add("The virtual arena reflects my inadequacies, a mirror that mercilessly reveals my shortcomings.");

        enemyLines.Add("My adversaries seem to possess godlike abilities, while I struggle to overcome my own digital ineptitude.");

        enemyLines.Add("I am the epitome of a glitched avatar, forever destined to be a footnote in the annals of e-sports history.");

        enemyLines.Add("I am the virtual embodiment of ineptitude, forever trapped in the pixelated purgatory of defeat.");

        enemyLines.Add("My gaming prowess is like a broken code, doomed to crash and burn with every attempt.");

        enemyLines.Add("I am the tragic hero of the digital realm, where victory slips through my fingers like corrupted data.");

        enemyLines.Add("Every defeat feels like a glitch in the matrix, a cruel reminder of my perpetual shortcomings.");

        enemyLines.Add("I am the unwelcome guest in the realm of e-sports, stumbling through the virtual landscape like a lost NPC.");

        enemyLines.Add("My gaming journey is a comedy of errors, where every wrong move becomes a punchline in the cosmic script.");

        enemyLines.Add("The virtual battlefield is my personal labyrinth of failure, where I wander aimlessly, constantly outplayed.");

        enemyLines.Add("I am the master of mistimed strategies and catastrophic misclicks, forever doomed to virtual blunders.");

        enemyLines.Add("My adversaries dance with digital grace, while I fumble through the pixels, a clumsy player in their elegant game.");

        enemyLines.Add("I am the glitch in the system, the anomaly that disrupts the seamless flow of victory, forever condemned to be the underdog.");*/
    }
}
