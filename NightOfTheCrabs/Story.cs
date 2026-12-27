using static NightOfTheCrabs.Output;

namespace NightOfTheCrabs;

public static class Story
{
    internal static void TitleSequence()
    {
        TypeWriteLine("\t\tNight of the Crabs!");
        TypeWriteLine(
@"
                                      ...----:.                                                                  
                                  .:=*+=-.-==++#*.                                                               
                               .-+=:            :*-                                                              
                             :+=.    .::-===-    .+=                                                             
                           :+-    :=+****++**+-:.:=+.                                                            
                         :+:   .=*##*##%@%#*****#**+.                                                            
                  ..   .*:   :=*###%@@*-         -#*   :+                                                        
                 -%****=   :+*###%@%=             .#   =@:                                                       
                .+%%%=   .=*###%@%-                   .=+:                                                       
               =%%#*.   -=#%*#%@*                     .-+:                                                       
             .*+%#=.  .-+#%**%@*.                    .- *:                  .:-:::..                             
            =+#%%-    -+#@*+%@#.                    .+ -*.                -*++=*+=*+++#*#+*..                    
            *%-%+    .=*%#+#@@-                  .:*+.*%-               -#-..:        ---*%#+.                   
           *%%%%:    -+*%+*@@%:             .=+%%*-: #%-               :#-     -#%#*-    .=%%*.                  
          :###%%:    +#%#+%@@%=         .:+%+=**-   -*-               .++.  .+###***#*.  .-%%%%:                 
         :#+#*%@*. .+%@%+*@@@@#.        .-*+=+*+ :=**                .=+::*+=::-=+#%*==. -#%%*:.                 
        -  #%%%%%*=+#@@%=*@@@%%+. .. .--:=+=-. =%%%-                 :#+*-        =@%###%@%%%#-                  
        =%%%%%%%%%*#@@@%#@@%%@@@*=*%%#+++:   =#@%-                   .*:    ..-+=+#%@%%%%%%*%=..                 
         +%%%%%%%%%%%%%%@%%##+=+++-+-.    -+%@#.                     --  -##+%##**#@%%%%%%%%%*-.                 
        =%%%%%%%%%%%%%%%%%%=           +*%%%+                           +*##+     -%%%%%%%%%%%==.                
      =++%%%%%%%%%%%%%%%%@*:       -*#%@%=                             :**  :+*+==*%%%%%%%%%%%%%#.               
      =+-%%%%%%%%%%%%%%%%@#-    =*%@@%-                                =*--   %@@%%%%%%%%%%%#%##=.               
    -##%%%%%%%%%%%%%%%%%%@%-.---+#%%                                   :+     ++%%%%%%%%%%%%%%%%-                
   +%%##%*%%%%%%%%%%%%%%%%@@%###%@#                                           +#%%%%%%%%%%##*#%#+:               
  .#++%%%**%%%%%%%%%%%%%%%%%%@@@@:       .+%%%%%%####**--::=*+.                .%%%%%%%%%%#%%%%%%#.              
  *%%%%%%%%%%%%%%%%%%%%%%%%%%%+-.    :+.:#-+#%%%%%%%%%%%%%%**%#%%%%%%%%%%%-      :+#%%%%%%%**+%%%%%%*            
 .+*##%**%%%%%%%%%%%%%%%%%%%%*%%##*:*#%%%=.    #%%%+#%%%%%%%%%%%%%%%%%%%%%%#+.*-  :%%%%%%%%##%%%%%%#             
*%#:#%%%%%%%%%%%#++##*%##   .%%-=%%%% :++:=-..-.:..-..+%%%%%%%- =#%%*. +%%%%%%%%#%%%%%%%%%%%%%%%%%%%%=           
%==:%%%%#%%%%%%%%%%%%%+.  +%%%%%%%%+::=%@#+--%@@@@+#-:...:#%+.*= ..=#+.  ::#%%%%%%##%%%%%%*%%%%%%%*-:%%+         
.#=%%%#+*%%%%***##%%%%#%%%%=:+=-++:.=.%%-.-@=...**..#==.........==..:**%%%%%%%%%+%*#%%%%%%%%%#=..#%%.            
:*%%%%%*+###%%%**-+#*#*#%%%%%*:-...+.*.#* :*-:=*+.#..+=....:.....#*##*+%%%=%--%+:+-:=+%#%#*---.-%%%%.            
#%#-*%%%%%%*+#**-==:..+%.=*%%%%%+=-.+...+#####%=+++-:**.....:.=%##=:::=-+:..%:.+:--=--*%%####***%%*              
   .#%%%%@%#*#++-...--.....:*-*%%%#++:.++*##%#=.:-:#*-=......*=+=..%*..........:::-=++#%%%%#*@*:**               
  -#%%-. =#%%%%%#+=-.=..-....=--+**%:***#%**%##**-%++=+.:.-=-##%=....-....*%..+=+*#*#%%+..-#*.                   
             =%#%#*====......=:+-:-*#=-#####**##=+#++*..--..:#+*:=::.=*+.=##-==*#%%+-...=*#%=                    
                 :+=-:..:%...*=:.-+*#*=:.=+=:=-:=...-=:...:.::#+:=*+-=**+=++++*#%+:---=-..:#@#.                  
           .=*+*+:=%#*+=-.=--=*+==-+%*+--:....-.......::-==...++**====++**##=-.:-:......:-+**==.  -.             
         .#**=*++=-=*%#+*=*=-=+===++*%=+***#+===-=====-.:...-=-+*#**+*#**#*+++++==-==++=++-#-:+#.-#*-.           
        =-. .*+--+=::+**#+**+++*****#*==:......==::.......:-.-++++*%@%#+..-=#+=*++=++-*+++**=..=**%*+:*          
      .=-=+=*%%*=-:..:-++***#*++*#%%%*++++--==*##+**#*+=-==-.++:-:=%#*=. :... ...*+:::-=++*%+-.-**++==.:.        
     .=+=-==*..+==+*-.:-.-**+*##+:-*=#*=+=..::...-++-::.....:.:==++##*#*+++=+++=+*--=+*+*#%%#-..+*#%-=:-+-       
     -+--=*+ .==-*+--**-...-+-.-:..:-:#*+*+*#**+==-+*=-:::-=--=-=-==-+##*==---%%##*+=**-:=*+#*=-+++%*+*=+++-     
     :..=#=  -+-=+*#*=+#*==%==---=+++**%#%*==----===%*=+==-:.-.-:-=+=*##*=+#*#**#*++##*##--=#=:.-= -#**.:=**.    
   .*-:=**   =.*++=..:*###*%+#*+*#*==-:+%+*###****#%#%%%###*==++====+*%%*:..=#++=+**#%*====**=:--+.  -#=.::::    
   .=.-++   .#.:=+.   .++#*%###+===--=**#*+*#%%#%@#*#*+=+*=-=++=#%#*##**+++==----=+==-::=++%#++-.++-  :++*#+-=.  
  +*:-=*=   #*=+=+.   +--.=*###+++=+*%%#+++##*=+*#%@#+-+##+=*#-::.-+%*+=-.-#+++**##+=+**#-.:#++-.=*-+. =+.-+==+  
  =-===+=   =--+#*-  +=:.=++===**++##%@***###+=**=:.     ........   :+#**=-+*:+***%#*#**   -*+==+**+:* :*--+=.:+ 
  *. =**#-  -+-=#=  -+**-++-   .-.=+#%*%#**#%#**#                     :**+**@**-=+#%#++%. .**++*::++=:- =+=*+  -+
  .  :**+#.  = -#+. -+-=+*      ==++%.  .=###%%-                       .-#%@#*.   :#**:+:  *=+#+  +#*: = .*#%* . 
  .: =%%%%.  - =%%:::-*%+.      =###=.      .                                     .*%*.*   *###*.-#%%*--- .=*#=: 
  .= =#:.:   .=-%*:--*-.        -*#.                                               -%:.#   :*=*+:-+++%#.=    .*- 
   =:=#.      -.#: :-#          .=#                                                :#.+-     .+-:+:  :*#--    =* 
   .+=+.      .--= .-#           =*                                                -=-.      .=-=-     ++::   .* 
   -+-        -*: -#.           =.                                              .::        .-:=.      --.    +   
      .-=.       .=. :                                                           .-.         .:-.        :.      
         .                                                                                  .--.                 
                                                                                            ..                  ");
        TypeWriteLine("\t\tA text adventure based on the novel by Guy N. Smith");
    }

    internal static void IntroText()
    {
     TypeWriteLine(@"
You are Cliff Davenport — marine biologist, man of science, and now, unwilling mourner.
The letter arrived three days ago, soaked in salt and sorrow. Your nephew Ian, along with his companion Julie, has vanished along the Welsh coast, near the brooding village of Barmouth. The official story is simple, convenient: an accident, the sea taking what it always does. But you know the sea. You’ve charted its moods, dissected its mysteries, listened to the rhythm of its tides like a man listens to his own heartbeat. And something in the story does not ring true.

There were marks—deep gouges in the sand like the dragging of claws. Whispers among the villagers of strange shapes moving in the surf at dusk. Mutilated livestock. Silence where there should be birdsong. You've read the signs, smelled the metallic tang of fear in the air.
This is no accident.

Your grief sharpens into resolve. You feel the old fire stirring—the need to understand, to hunt, to destroy what should not exist. The authorities offer platitudes and urge you to leave things be, but you've never trusted men who speak softly over sealed files.
And so you prepare.

With a satchel of field gear and a battered notebook, you board a train bound for the coastal outpost of Llanbedr, a place carved into the cliffs and haunted by tides older than memory. Locals avoid its beaches. Fishermen speak of colossal shadows moving beneath the waves. The air there tastes of brine and blood.
You are no longer just a biologist.

You are a man with nothing to lose — and monsters to fight.");
    }

    internal static void PostIntro()
    {
     TypeWriteLine(@"
The living room is quiet but for the low tick of the mantel clock, each second like the measured beat of a pulse. Outside, the late afternoon dims into the cold wash of twilight. You sit in your high-backed chair, one hand resting on the armrest, the other curled loosely around a tumbler of untouched whisky. The drink is for show, mostly — a gesture to civility in the face of chaos.

Grief lingers at the edge of your thoughts, a cold shadow pressing at the corners of your mind. But you do not let it in. Grief is a luxury you cannot yet afford. Instead, you turn your focus inward — cataloguing facts, weighing possibilities, mentally assembling the puzzle from scattered, blood-streaked pieces.
You stare at the fire, not seeing it.

Ian is gone. That much is certain. But the sea doesn’t leave claw marks in the sand. And animals don’t simply vanish without a trace. Something is wrong — unnaturally wrong. And that thought does not terrify you. It intrigues you.
You are not a man who succumbs to hysteria. You are a man of logic, discipline, and quiet conviction. The unknown does not frighten you — it beckons.");
    }

    internal static void MilitaryArrest()
    {
        TypeWriteLine(@"
You settle the glasses on the nearest of the small aircraft, working the focus back and forth. Its lines are those of a jet shrunk to glider size, silent and predatory on the runway. You study the undercarriage carefully: two ordinary wheels, nothing more. No exotic landing gear, no secret device. Which means the prints out on the sand were made by something else entirely.

The thought has barely formed when a voice cuts through the grass behind you.
'Don't move.'
You turn your head. A man in uniform is kneeling barely five yards away, and what he holds is not a rifle but a compact automatic pistol, aimed steadily at your back. A second figure rises at your other side. You never heard either of them approach.
'On your feet. Slowly.'
There is nothing to be gained by arguing with a cocked pistol. You stand, and the walk to the gate is short and utterly silent. More uniforms appear from nowhere as you pass through the wire, falling in on either side of you, and every time you slow down something hard prods between your shoulder blades. On the beach, barely a few hundred yards away, families are pitching tents and playing games, unaware that anything at all is happening.
You are led to a squat, flat-roofed concrete building set apart from the huts. The door is unlocked, you are pushed over the threshold, and before you can get your bearings the door swings shut and the lock clicks home.");
TypeWriteLine("\nEnd of Chapter One.");
    }

    internal static string InterrogationAndRelease()
    {
TypeWriteLine(@"
The man behind the table asks your name, your profession, and why you were watching a restricted airfield. You tell him about Ian and Julie, and about the impossible tracks on the beach. He writes nothing down.

'This is wasting both our evenings,' you say. 'I am here because my nephew vanished. If you mean to keep me, ring Sir Ronald Bradley. He is an old friend, and he will confirm who I am.'

The officer studies you, then gestures to the telephone. You dial the number from memory. Bradley answers on the second ring. His voice is calm, but it hardens when you explain where you are. He tells the officer to expect a call from his office, then promises to have you out before the night is over.

The wait is long enough for the light beyond the wired window to fade. At last the officer returns. 'Sir Ronald confirms your account. The War Department apologises for the inconvenience.' The handcuffs come off. 'You will speak to no one about what you saw inside this fence.'

'I saw nothing inside your fence,' you say. 'Only the outside of it.'

A jeep takes you back across the island and leaves you at Mrs Jones's guesthouse. In the lounge, a woman you have not met looks up from a paperback she is clearly not reading. Mrs Jones hurries over, hands wringing. 'Professor! Goodness me, we'd heard the military had taken somebody—'

'I'm back, Mum,' you say. 'And this time I'm staying out of trouble.' You are not at all sure that you mean it.");

NightOfTheCrabs.World.World.ReleaseToHotelLounge();
return string.Empty;
    }

    internal static string CrabLanding()
    {
var patIsPresent = NightOfTheCrabs.World.World.IsPatAtCurrentLocation;
NightOfTheCrabs.World.World.AwardChapterPoints("witness-crab-landing", patIsPresent ? 6 : 4);

TypeWriteLine(patIsPresent
    ? @"
The sun drops behind the headland and dusk comes up out of the sea like a slow tide. Pat has gone quiet beside you, her arm through yours, both of you watching the water go from silver to pewter to black.
Then she squeezes your arm. 'Cliff. Look at the sand.'
Not the water. The sand. The wet flats below you are moving. Shapes are rising out of them, dozens of them, then hundreds: crabs, but crabs the size of dogs, their shells dark and glistening, their legs whispering over the sand in a dry, scraping chorus. They pour out of the sea in a silent, scuttling flood."
    : @"
The sun drops behind the headland and dusk comes up out of the sea like a slow tide. Alone at the water's edge, you watch the sea go from silver to pewter to black.
Then you notice the sand.
Not the water. The sand. The wet flats below you are moving. Shapes are rising out of them, dozens of them, then hundreds: crabs, but crabs the size of dogs, their shells dark and glistening, their legs whispering over the sand in a dry, scraping chorus. They pour out of the sea in a silent, scuttling flood.");
TypeWriteLine(@"
'They're coming ashore,' you hear yourself say. 'Good God, they're coming ashore.'
Up the beach, near the cave, a lantern is swinging. Old Bartholomew is out with his sack, stooping over the tideline. You open your mouth to shout a warning.
What happens next happens too fast to stop and too slow to forget. The lantern swings wildly, once, twice. The old man straightens, turns, and the night swallows his cry whole. Then the lantern is down, and the scrabbling of a thousand legs rolls over the beach like rain.
");
TypeWriteLine(patIsPresent
    ? @"You are running before you have decided to run, Pat's hand locked in yours, but by the time you reach the cave there is no Bartholomew. There is only his sack, split and empty, and a wide drag-trail of dark marks leading down to the water.
You stand with Pat's shoulders shaking under your hands, both of you staring at the sea. Out on the black water, faint and far, the surface is still moving."
    : @"You run toward the cave, but by the time you reach it there is no Bartholomew. There is only his sack, split and empty, and a wide drag-trail of dark marks leading down to the water.
Alone, you stare out at the black water. Faint and far, the surface is still moving.");
TypeWriteLine(@"

End of Chapter Two.");
return string.Empty;
    }
}